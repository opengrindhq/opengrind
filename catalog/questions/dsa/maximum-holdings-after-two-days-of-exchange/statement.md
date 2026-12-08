You start with `1.0` units of `initial_currency`. Two days of exchange rates are given, and each day lists the conversions you may make that day.

- On day 1, `pairs1[i] = [from, to]` with `rates1[i]` means you can turn `from` into `to` at that rate. You can also turn `to` back into `from` at `1 / rates1[i]`.
- Day 2 works the same way, with `pairs2` and `rates2`.

Each day you may make any number of conversions, including none, using that day's rates. Day 1 comes before day 2. The two days' rates are independent of each other. On any one day, the rates never contradict each other, and the currency pairs form no cycle.

Return the largest amount of `initial_currency` you can hold after both days.

## Constraints

- `initial_currency` has between 1 and 3 uppercase English letters.
- `1 <= pairs1.length <= 10` and `1 <= pairs2.length <= 10`.
- Each currency code has between 1 and 3 uppercase English letters.
- `rates1.length == pairs1.length` and `rates2.length == pairs2.length`.
- `1.0 <= rates1[i] <= 10.0` and `1.0 <= rates2[i] <= 10.0`.
- The answer is at most `5 * 10^10`.
