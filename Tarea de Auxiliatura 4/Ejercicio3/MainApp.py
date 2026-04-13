from Clases import Persona, Estudiante,Docente

class App:
    def ejecutar(self):
        # B)
        print("Estudiantes---------------------------")
        # Creamos a los estudiantes
        est = Estudiante("Nivardo", "1234567",21,12331,"Informatica")
        print(est)
        est2 = Estudiante("Yesixa","213421",23,90878,"Informatica")
        print(est2)
        print("Docente-------------------------------")
        #creamos al docente:
        doc =  Docente("Alberto","12123",34,20,3000)
        print(doc)
        
        
        #C) verificar si un  estudiante tiene la misma edad que el docente:
        #sobrecarga de operador == (__eq__)
        if est == doc:
            print("misma edad...")
        else:
            print("!=")

        print("------------------------------------------------")
        #D)verificar si 2 est son de la misma carrera:
        if est.tiene_misma_edad(est2):
            print("la misma edad...")
        

if __name__ == "__main__":
    App().ejecutar()