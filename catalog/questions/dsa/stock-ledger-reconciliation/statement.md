Two lists of stock records come from a day's books, and a third list gives the expected end-of-day counts. Each record has the form `name:number`. A name is made of letters and digits and is never empty. The three inputs are `start`, `transactions` and `ending`.

Apply every change in the transactions list to the starting counts, then compare the result with the final list (`ending`). A stock that is missing from a list counts as 0 in that list.

Return one line for each stock whose computed final count differs from its count in the final list. Each line is `name:difference`, where difference is the computed count minus the final count, with a minus sign when it is negative. Sort the lines by name in ascending order of character codes (digits come before uppercase letters, which come before lowercase letters). Names are case-sensitive. If every stock matches, return an empty list.

Each name appears at most once in the start list and at most once in the final list. A name may appear many times in the transactions list. Running counts may go below zero.

## Constraints

- `0 <= len(start), len(transactions), len(ending) <= 100000`
- Each start count is an integer from `0` to `10000`.
- Each transaction change is an integer from `-10000` to `10000`. A negative change is a sale.
- Each final count is an integer from `-10^9` to `10^9`.
- Stock names are 1 to 10 letters or digits.
