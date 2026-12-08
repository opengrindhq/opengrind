## Apply both formulas

Kelvin is Celsius plus 273.15. Fahrenheit is Celsius times 1.8, plus 32. Each is a single arithmetic step, so the answer is the pair of results, returned as a list. The work is constant time and constant space: there is nothing to loop over and nothing to search.

Take 25 Celsius as a walk through:

- Kelvin: 25 + 273.15 = 298.15
- Fahrenheit: 25 × 1.8 = 45, then 45 + 32 = 77

The answer is `[298.15, 77]`.

Keep the full values until you return them. The checker accepts an error of up to 10^-5. Cutting the Fahrenheit value to two decimal places can be off by half a hundredth, which is too far. For example, 13.37 Celsius is 56.066 Fahrenheit, and rounding it to 56.07 fails.
