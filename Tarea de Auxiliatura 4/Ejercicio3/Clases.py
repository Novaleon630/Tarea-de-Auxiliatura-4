# A)
class Persona:
    
    #constructor con parametros;
    def __init__(self, nombre, carnet, edad):
        self._nombre = nombre
        self._carnet = carnet
        self._edad = edad
    #un metodo para que se muestre y herede a las clases hijas.
    def __str__(self):
        return f"Nombre: {self._nombre} | CI: {self._carnet} | Edad: {self._edad}"

    def __eq__(self, px):
        return self._edad == px._edad

#CLASE ESTUDIANTE QUE HEREDA DE LA CLASE PERSONA:
class Estudiante (Persona):
    
    #creamos el constructor con super;
    def __init__(self, nombre, carnet, edad,matricula, carrera):
        #llamamos al constructor de la clase padre;
        super().__init__(nombre, carnet, edad)
        self._matricula = matricula
        self._carrera = carrera
    #---------------------------------------
    def __str__(self):
        return f"{super().__str__()} ,Matricula: {self._matricula}, Carrera: {self._carrera}"
    #metodo para verificar si 2 estudiantes estan en la misma carrera
    def tiene_misma_edad(self, otra_persona):
        return self._carrera == otra_persona._carrera 
        
    
#CLASE DOCENTE QUE HEREDA DE LA CLASE PERSONA: 
class Docente(Persona):
    def __init__(self, nombre, carnet, edad, antiguedad, sueldo):
        super().__init__(nombre, carnet, edad)
        self.__antiguedad = antiguedad
        self.__sueldo = sueldo
    #/-
    def __str__(self):
        return f"{super().__str__()}, Antiguedad: {self.__antiguedad}, Sueldo: {self.__sueldo}"
        
        
    
        
    
