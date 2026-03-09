# Actividad-2_U2-Singleton

# 🚨 Sistema Central 911 – Implementación del Patrón Singleton

![C#](https://img.shields.io/badge/C%23-Programming-blue)
![Design Pattern](https://img.shields.io/badge/Design%20Pattern-Singleton-green)
![UML](https://img.shields.io/badge/UML-Class%20Diagram-orange)
![Status](https://img.shields.io/badge/Status-Academic%20Project-success)

---

# Instituto Tecnológico de Tijuana

**Tecnológico Nacional de México**  
**Subdirección Académica**  
**Departamento de Sistemas y Computación**

**Carrera:** Ingeniería en Sistemas Computacionales  
**Materia:** Patrones de Diseño  
**Alumno:** Kevin Jonathan Rivas Pérez  
**Docente:** Maribel Guerrero Luis  
**Semestre:** Enero - Junio 2025  

---

# Descripción del Sistema

El sistema simula el funcionamiento básico de una central de emergencias.

Características del sistema:

- Existe una única central de emergencias.
- Se generan operadores con nombres aleatorios.
- Cada operador puede atender distintos tipos de emergencias.
- La central conecta las llamadas con los operadores disponibles.

Tipos de emergencias considerados:

- Incendio
- Accidente
- Violencia
- Intento de suicidio

---

# UML de Clases

```mermaid
classDiagram
    class Central_911 {
        -Central_911 _instance
        -object _lock
        -string Central
        -Central_911()
        +Obtener_Instancia() Central_911
        +ConectarLlamada(Operador operador, string tipoEmergencia)
    }

    class Operador {
        +int Id_Operador
        +string Nombre
        +Operador(int id, string nombre)
        +AtiendeEmergencia(string tipoEmergencia)
    }

    class Program {
        -Random rnd
        -string[] nombres
        +CrearOperadorAleatorio(int id)
        +Main(string[] args)
    }

    Central_911 --> Operador : conecta llamada
    Program --> Central_911 : usa
    Program --> Operador : crea
```
# Identificar y explicar

## 1. Atributo estático de la instancia

Este atributo es estático, lo que significa que pertenece a la clase y no a un objeto específico. Su función es almacenar la única instancia de la clase Central_911.

Cuando el programa solicita la instancia mediante el método Obtener_Instancia(), se verifica si _instance es null. Si es así, se crea un nuevo objeto; de lo contrario, se devuelve la instancia ya existente.

De esta manera, se asegura que solo exista una instancia de la clase durante toda la ejecución del programa, cumpliendo con el principio del patrón de diseño Singleton.

```csharp
private static Central_911 _instance;
```

## 2. Constructor

El constructor de la clase Central_911 está definido como privado. Esto significa que ninguna otra clase puede crear objetos de esta clase utilizando la palabra clave new.

La razón de hacer el constructor privado es controlar la creación de instancias de la clase. En lugar de permitir que cualquier parte del programa cree objetos libremente, se obliga a que la instancia se obtenga únicamente mediante el método Obtener_Instancia().

Esto permite que la propia clase controle cuántos objetos existen, garantizando que solo haya una instancia del sistema central de emergencias.

```csharp
private Central_911()
{
    Central = "Central 911";
}
```

## ¿Por qué no se pueden crear múltiples objetos?

No es posible crear múltiples objetos de la clase `Central_911` debido a dos características clave implementadas en el patrón de diseño **Singleton**.

### 1. Constructor privado

La clase `Central_911` tiene su constructor definido como **privado**:

```csharp
private Central_911()
{
    Central = "Central 911";
}

```
Al ser privado, ninguna otra clase puede crear objetos de esta clase utilizando la palabra clave new. Esto significa que el programa no puede hacer algo como: `Central_911 central = new Central_911();` Debido a esta restricción, la creación de objetos queda controlada únicamente por la propia clase.

# Conclusiones

Como nos explico maestra en este patrón permite asegurar que solo exista **una única instancia de la clase llamada `Central_911`**, la cual se encarga de gestionar todas las llamadas recibidas por el sistema.

Durante la implementación se pudo comprender la importancia de utilizar un **atributo estático para almacenar la instancia única**, así como la necesidad de definir el **constructor como privado** para evitar que otras clases puedan crear objetos directamente. De esta forma, se garantiza que el acceso a la instancia se realice únicamente a través del método `Obtener_Instancia()`.

Además, esta actividad permitió reforzar conceptos fundamentales de la programación orientada a objetos como **clases, objetos, métodos y encapsulación**, así como comprender cómo los **patrones de diseño ayudan a resolver problemas comunes en el desarrollo de software**.

el patrón Singleton es especialmente útil en sistemas donde se requiere un **punto central de control**, como en sistemas de configuración, manejo de recursos compartidos o servicios centrales dentro de una aplicación, tal como se muestra la actividad echa por la profesora con la simulación de una central de emergencias.
