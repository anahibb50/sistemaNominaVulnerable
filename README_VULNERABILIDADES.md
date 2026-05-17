# README_VULNERABILIDADES

Este proyecto es un laboratorio academico vulnerable controlado. Las siguientes debilidades se dejaron de forma intencional para exposicion en clase.

## 1. SecretKey hardcodeada

- Nombre: SecretKey hardcodeada en codigo fuente
- Descripcion: la clave usada para firmar JWT esta escrita directamente en el codigo.
- Ubicacion: `Sistema.Auto.Nomina.API/Config/JwtSettings.cs`
- Impacto: si el repositorio se expone, un atacante podria falsificar tokens validos.
- Evidencia esperada para capturas: mostrar la constante `LAB_SECRET_KEY_DO_NOT_USE_IN_PRODUCTION_123456789`.
- Riesgo: alto.
- Mitigacion recomendada: mover la clave a variables de entorno o a un gestor de secretos y rotarla inmediatamente si fue expuesta.

## 2. Configuracion sensible expuesta

- Nombre: credenciales visibles en configuracion de desarrollo
- Descripcion: el archivo `appsettings.Development.json` contiene la cadena de conexion y datos sensibles de desarrollo.
- Ubicacion: `Sistema.Auto.Nomina.API/appsettings.Development.json`
- Impacto: si el archivo llega a un repositorio publico, se filtran credenciales y topologia basica del entorno.
- Evidencia esperada para capturas: mostrar la seccion `ConnectionStrings` y la advertencia de laboratorio.
- Riesgo: alto.
- Mitigacion recomendada: excluir el archivo del control de versiones y usar secretos por entorno.

## 3. Falta de .gitignore adecuada

- Nombre: archivo de ejemplo con exclusiones insuficientes
- Descripcion: se incluye un `.gitignore_malo_ejemplo.txt` que omite reglas importantes.
- Ubicacion: `.gitignore_malo_ejemplo.txt`
- Impacto: podrian subirse archivos de configuracion sensible, artefactos de compilacion y metadatos locales.
- Evidencia esperada para capturas: comparar `.gitignore_malo_ejemplo.txt` con `.gitignore_seguro_ejemplo.txt`.
- Riesgo: medio.
- Mitigacion recomendada: usar reglas completas para `bin/`, `obj/`, `.vs/`, archivos de usuario, `.env` y configuraciones sensibles.

## 4. Fuga de artefactos de compilacion simulada

- Nombre: exposicion potencial de binarios compilados
- Descripcion: si una carpeta como `bin/Release/net9.0` se subiera al repositorio, terceros podrian inspeccionar ensamblados y metadatos del sistema.
- Ubicacion: escenario documentado en este README y en el ejemplo de `.gitignore`.
- Impacto: aumenta la superficie de analisis del sistema y facilita fugas de informacion tecnica.
- Evidencia esperada para capturas: mostrar el apartado conceptual de artefactos de compilacion y el `.gitignore` incorrecto.
- Riesgo: medio.
- Mitigacion recomendada: ignorar artefactos de compilacion y revisar el repositorio antes de publicar.

## 5. Falta de ofuscacion de ensamblados .NET

- Nombre: ensamblados .NET susceptibles de analisis
- Descripcion: los binarios .NET conservan mucha metadata y logica legible si no se protegen adecuadamente.
- Ubicacion: riesgo conceptual asociado a cualquier DLL publicada del proyecto.
- Impacto: facilita comprender modelos, flujos de negocio, nombres de clases y algunos secretos si estan embebidos.
- Evidencia esperada para capturas: explicar que un ensamblado expuesto sin proteccion incrementa el riesgo de ingenieria inversa.
- Riesgo: medio.
- Mitigacion recomendada: no exponer binarios innecesarios, usar ofuscacion donde corresponda y eliminar secretos del codigo.

## 6. Contrasenas en texto plano

- Nombre: credenciales almacenadas sin hashing
- Descripcion: los usuarios semilla guardan contrasenas directamente en base de datos para simplificar el laboratorio.
- Ubicacion: `Sistema.Auto.Nomina.API/Models/Usuario.cs` y `Sistema.Auto.Nomina.API/Services/SeedDataService.cs`
- Impacto: una filtracion de base de datos expone inmediatamente las credenciales.
- Evidencia esperada para capturas: mostrar usuarios semilla `admin1` y `empleado1`.
- Riesgo: alto.
- Mitigacion recomendada: usar hashing robusto con sal, por ejemplo ASP.NET Core Identity o BCrypt/Argon2.
