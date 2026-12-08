## Check every interval

Start at each day and add up the scores from there: +1 for a tiring day, -1 for any other. Whenever the score is positive, the interval from that start to the current day is well-performing, so keep the longest one. Every interval is checked, so the answer is correct. But with 10,000 days there are about 50 million intervals, which is too slow. Time O(n²). Space O(1).

## Running totals and a stack of starts

Turn the days into running totals. Let `score[i]` be the total of the first `i` days, with `score[0] = 0`. The days from `i + 1` to `j` form a well-performing interval exactly when `score[j] > score[i]`. So the question is: for each end `j`, what is the earliest start `i` with a lower total?

A start only matters if its total is lower than every start before it. Any later start with a higher total is worse, because the earlier one is further back and has a lower total. Keep those new lows on a stack, in order.

Then scan the ends from the right. While the total at the end is above the total at the top start, that start gives an interval of length `end - start`. Pop it: any smaller end would only give a shorter interval from this start.

On the first example, `hours = [12, 1, 11, 10, 2]`, the scores are +1, -1, +1, +1, -1, so the totals are 0, 1, 0, 1, 2, 1. The only start kept is 0, because every later total is at least 0. Scanning from the right, the end at position 5 has total 1, which is above 0, so the interval is 5 - 0 = 5 days long.

Time O(n). Space O(n).
