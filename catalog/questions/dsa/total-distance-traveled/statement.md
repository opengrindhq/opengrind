A truck carries fuel in two tanks, a main tank and a spare tank. The inputs `main_tank` and `additional_tank` are the litres each one holds when the trip begins.

The truck drives 10 km on each litre it burns from the main tank. Each time the truck has burned another 5 litres in total, one litre moves from the additional tank into the main tank, as long as the additional tank still holds at least one litre. The move happens even if the main tank has just run empty. It happens only at those marks, never between them.

Return the greatest distance, in km, that the truck can drive.

## Constraints

- `1 <= main_tank <= 100`
- `1 <= additional_tank <= 100`
