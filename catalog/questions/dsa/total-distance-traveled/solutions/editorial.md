## Count the refills, then add them to the main tank

Each refill adds one litre, and it happens at a 5-litre mark. The truck burns the main tank's fuel plus every refilled litre, and every litre is 10 km. So the answer is 10 times `main_tank` plus the number of refills.

The number of refills is limited two ways. The reserve can supply only `additional_tank` litres. The main tank must also reach each mark: the j-th mark is reached only if the tank has at least one litre left when the burn gets there, which works out to `4j + 1 <= main_tank`. So the number of refills is `min(additional_tank, (main_tank - 1) // 4)`.

This takes constant time and space.

A slower way is to simulate one litre at a time and move fuel at each mark. With at most 100 litres in the main tank, that is quick too, and it is a good check on the formula.

Walk through `main_tank = 9` and `additional_tank = 1` from the example:

- The reserve can give 1 litre. The main tank can reach both the mark at 5 and the mark at 10: `(9 - 1) // 4 = 2`, so the marks allow 2 refills, and the reserve caps it at 1.
- Total litres burned: 9 + 1 = 10. Distance: 10 × 10 = 100 km.

Simulated: after 5 litres, the main tank holds 4 + 1 = 5 and the reserve is empty. After 10 litres the main tank is empty, and no refill comes.
