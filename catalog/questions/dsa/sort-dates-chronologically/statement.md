Each test gives a list of calendar dates. Each date is `[day, month, year]`, so `[13, 6, 2007]` is 13 June 2007.

The values are not checked against each month's length (for example `[31, 2, 2010]` can appear); treat every date as given and compare only by the numbers.

Return the same dates in chronological order, earliest first. A date comes before another if its year is smaller. If the years match, the smaller month comes first. If the year and month both match, the smaller day comes first. Identical dates can appear in any order, since they look the same.

Each call handles one test case. Do not change any date's values, and do not drop or add dates.

## Constraints

- `1 <= dates.length <= 200000`
- `dates[i].length == 3`
- `1 <= dates[i][0] <= 31`
- `1 <= dates[i][1] <= 12`
- `2000 <= dates[i][2] <= 2099`
