A truck carries fuel in two tanks, a main tank and a reserve. When the trip begins, they hold `main_tank` and `additional_tank` litres.

The truck drives 10 km on each litre it burns from the main tank. Every 5 litres burned in total is a mark. At each mark, one litre moves from the reserve into the main tank, as long as the reserve still holds one. This happens even if the main tank has just run empty. No fuel moves between marks.

Return the greatest distance, in km, that the truck can drive.

<figure data-figure="question"></figure>

## Constraints

- `1 <= main_tank <= 100`
- `1 <= additional_tank <= 100`
