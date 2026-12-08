## Search over the day, testing each guess with one scan

Suppose we ask whether `m` bouquets can be made by some day `d`. Bushes that have bloomed by `d` count as in bloom, the rest do not. Scan the row once, counting how many runs of neighbouring bushes in bloom there are. A run of length `L` makes `L // k` bouquets, and the bushes in a run can be used only in that run. Add up the bouquets and compare the total with `m`. That is one test for one day, and it takes one pass over the row.

Making bouquets only gets easier as days pass, since bushes stay in bloom. So the tests split the days into two parts: days too early, where the test fails, and days late enough, where it passes. The first late-enough day is the answer. Search for it by halving the range between the earliest and the latest bloom day, which takes about 30 tests for days up to 10^9.

If `m * k` is more than the number of bushes, no set of bouquets can fit, so return -1 at once. Otherwise the latest bloom day always passes the test, so the search always finds an answer.

Take `bloom_day = [4, 9, 2, 6, 11, 3]` with `m = 2` and `k = 2`. The range is from day 2 to day 11.

- Test day 6: bushes in bloom are at positions 0, 2, 3 and 5. Only the run at positions 2 and 3 has two bushes, so one bouquet. Too early, so the range becomes days 7 to 11.
- Test day 9: positions 0 to 3 are in bloom, a run of four, which makes two bouquets. Enough, so the range becomes days 7 to 9.
- Test day 8: only one bouquet again. Too early, so the answer is day 9.

Cost: about 30 scans of the row, so O(n log D) time for `n` bushes and largest bloom day `D`. Only a few numbers are kept, so the space is O(1).
