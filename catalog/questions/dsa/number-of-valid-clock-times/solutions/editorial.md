## Fill in every mark

A question mark could be any of ten digits, but a clock doesn't allow every result. An hour of 32 is not a time.

The direct way is to try everything. Replace each `?` with all ten digits, which builds every string the pattern could be. Then keep the strings with an hour up to 23 and a minute up to 59, and count them.

The picture below does this for `?2:?8`. Rows are the choices for the first mark, and columns are the choices for the second. Watch the shape that is left when the bad hours and minutes are gone.

<figure data-figure="every-filling"></figure>

This is correct. Each possible string is built once, and each one is checked against both limits.

Each question mark makes the list ten times longer. With `k` marks that is O(10^k) time, and O(10^k) space to keep the strings. Four marks make 10,000 strings, so it is fast enough here. But most of them were never times: `??:??` has only 1,440 real ones.

## Match each hour and each minute

The real times above form a full block, because the hour and the minute don't affect each other. Any hour that fits can go with any minute that fits. So we don't need the times themselves. We need the number of hours and the number of minutes, and we multiply them.

To count the hours, go through the real ones, 00 to 23. An hour fits when each of its two digits is the same as the pattern's digit, or the pattern has `?` there. Count the minutes the same way, from 00 to 59. This is called enumeration: listing every candidate and testing each one.

The picture below runs it on the same pattern, `?2:?8`. Watch the two green groups grow on their own, and multiply only at the end.

<figure data-figure="two-counts"></figure>

### Why it's correct

Every real time is one real hour with one real minute. It matches the pattern exactly when both parts match. So each pair of a fitting hour and a fitting minute is one answer, and no answer is counted twice.

The loops never go past 23 or 59, so there is no bad value to throw away later.

### The trap: one digit at a time

It is tempting to give every `?` ten choices and multiply. On `2?:??` that gives 1,000. But after a 2, the second hour digit can only be 0 to 3, so there are 4 hours and 60 minutes. The answer is 240.

Smaller limits for each digit don't fix it. Say the first hour digit has three choices, 0 to 2. On `?9:??` that counts 29 as an hour and gives 180. Only 09 and 19 are real, so the answer is 120. The two digits of the hour depend on each other, so test the hour as a whole number.

### Cost

There are always 24 hours and 60 minutes to test, 84 values in all. That is O(1) time, however many digits are hidden. We keep only a few numbers, so it is O(1) space.
