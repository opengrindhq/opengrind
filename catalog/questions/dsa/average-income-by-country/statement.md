Each position in the two lists describes one person. `countries[i]` is the country of person `i`, and `incomes[i]` is that person's income.

For every country, find the average income of its people, rounded down to a whole number.

Return one string per country in the form `country=average`. Sort the strings by country name in ascending order, comparing names character by character by character code (so a space comes before any letter, and uppercase letters come before lowercase ones). Two names count as the same country only if they match exactly, letter case included.

## Constraints

- `1 <= countries.length <= 10^5`
- `incomes.length` equals `countries.length`
- Each country name uses only letters and spaces, and is between 1 and 20 characters long
- `0 <= incomes[i] <= 10^9`
