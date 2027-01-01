## Pattern

Grouping with a hash map: one pass over the items, keeping a small running summary for each group.

## Key insight

A country's average needs only its total and its head count. Both can be updated one person at a time, so a single pass fills them for every country at once.

## Questions that lead there

1. Show `question`. How would you work out the average for just one country?
2. Now do every country that way. Show `reread`, then step through it. What does each country cost?
3. With 100,000 people and 43,000 countries, how many reads is that?
4. While you work on one country, what happens to the incomes of the others? Could you use them right away?
5. What is the least you must remember about a country to get its average at the end?
6. Where would you keep that, so you can go straight to it from the country's name? Show `tally`, then step through it.
7. Could you store only the average and update that? Show `only-averages`, and watch the third person from one country.
8. When is it safe to divide, and in what order do the countries go out? Show `divide`, then step through it.

## Traps

- **Keeping only a running average.** Ask: "How many people does that number stand for?" Let them run `two-countries-typical`.
- **Rounding to the nearest.** Ask what an average of 2.5 should become. Let them run `rounding-trap`.
- **Returning countries in the order they were met.** Ask what order the answer needs. Let them run `unsorted-countries`.
- **Ignoring upper and lower case.** Ask whether two names with different capitals are the same country. Let them run `case-matters`.
- **A 32-bit total in C++ or Java.** Ask how large one country's total can get. Let them run `one-country-big`.

## Prerequisites

- Lists, and a single pass over them.
- A map from a name to a number, and what a lookup in it costs.
- Integer division, which rounds down when the numbers are not negative.
