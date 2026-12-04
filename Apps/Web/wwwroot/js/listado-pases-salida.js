function ListadoPases()
{
    const self = this;

    const hidNumControl = document.getElementById("hidNumControl");

    this.registros = ko.observableArray([]);

    this.cargarPases = async () => {
        const resp = await fetch("http://localhost:5000/pases-salida/" + hidNumControl.value);

        if(resp.ok){
            const datos = await resp.json();

            const formatoFecha = new Intl.DateTimeFormat("es-MX", {
                year: "numeric",
                month: "2-digit",
                day: "2-digit"
            });

            const formatoHora = new Intl.DateTimeFormat("es-MX", {
                hour: "2-digit",
                minute: "2-digit"
            });

            const datosProcesados = datos.map(x => {
                return {
                    ...x,
                    Fecha: formatoFecha.format(new Date(x.Fecha)),
                    Hora: formatoHora.format(new Date(x.Fecha))
                };
            });

            self.registros(datosProcesados);
        }
    };

    this.eliminar = async (registro) => {
        if(confirm("¿Desea eliminar el pase de salida con fecha " + registro.Fecha + "?")){
            const respuesta = await fetch("http://localhost:5000/pases-salida/" + registro.IdRegistro, {
                method: "DELETE"
            });

            if(respuesta.ok){
                self.cargarPases();
            }
        }
    };
}