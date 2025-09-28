Este es el directory por default para leer el archivo de Data.

El nombre del archivo por default es **Data.json**, debes crearlo y agregar tu información a consultar.

Tiene la siguiente estructura

```
{
  "People": [
    {
      "Dni": "0123456789",
      "Birthday": "1970-01-01",
      "DniExpirationDate": "2025-12-31",
      "FingerprintCode": "X123X123",
      "Name": ¨"NONAME NOLASTNAME",
      "HasLegalImpediment": null,
      "IsGovernmentEmployee": null,
      "IsSepsAsoMember": null
    },

    {
      "Dni": "0123456789",
      "Birthday": "1970-01-01",
      "DniExpirationDate": "2025-12-31",
      "FingerprintCode": "X123X123",
      "Name": null,
      "HasLegalImpediment": null,
      "IsGovernmentEmployee": null,
      "IsSepsAsoMember": null
    },

    {
      "Dni": "0123456789",
      "Birthday": "1970-01-01",
      "DniExpirationDate": "2025-12-31",
      "FingerprintCode": "X123X123",
      "Name": null,
      "HasLegalImpediment": true,
      "IsGovernmentEmployee": false,
      "IsSepsAsoMember": true
    }
  ]
}

```

Usando los Checkers implementados en esta solución se logra completar los datos restantes

- **Dni**. Requerido. Número de cédula de ciudadanía
- **Birthday**. Requerido. Fecha de nacimiento en formato yyyy/MM/dd
- **DniExpirationDate**. Requerido. Fecha de expiración de la cédula de ciudadanía en formato yyyy/MM/dd
- **FingerprintCode**. Requerido. Es el código dactilar que se encuentra en la cédula de ciudadanía.
- **Name**. Son los apellidos y nombres de la persona.
- **HasLegalImpediment**. Usado y actualizado por el Checker LegalImpedimentChecker.
- **IsGovernmentEmployee**. Usado y actualizado por el Checker GovernmentEmployeeChecker.
- **IsSepsAsoMember**. Usado y actualizado por el Checker SepsAsoMemberChecker.

Se pueden crear más campos pero depende de los Checkers implementados. Los aquí mostrados están implementados por los checkers iniciales

- LegalImpedimentChecker
- GovernmentEmployeeChecker
- SepsAsoMemberChecker