You have a shop's stock records for one day, in three lists:

- `start`: the count of each stock at the start of the day.
- `transactions`: changes to the counts during the day. A negative change is a sale.
- `ending`: the final list, with the count each stock should have at the end of the day.

Each record is a string of the form `name:number`.

A stock's computed count is its starting count plus all its changes. A stock that is missing from a list counts as 0 in that list.

Return one line, `name:difference`, for each stock whose computed count differs from its count in the final list. The difference is the computed count minus the final count, so it can be negative.

<figure data-figure="question"></figure>

Sort the lines by name, in ascending order of character codes: digits, then uppercase letters, then lowercase letters. If every stock matches, return an empty list.

A name appears at most once in `start` and at most once in `ending`. It may appear many times in `transactions`. Names are case-sensitive. A count may go below zero during the day.

## Constraints

- `0 <= len(start), len(transactions), len(ending) <= 100000`
- Each starting count is an integer from `0` to `10000`.
- Each change is an integer from `-10000` to `10000`.
- Each final count is an integer from `-10^9` to `10^9`.
- Each name is 1 to 10 letters or digits.
