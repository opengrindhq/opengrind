## Halve the widest gap each time

Putting each new station in the middle of the widest gap feels natural, and it is the first idea most people try. It is not always right. One gap can take several stations at once, and sometimes the best move is to spend a station on a gap that is not the widest. This approach fails on the halving trap test.

## Binary search on the largest gap

Guess a largest gap `d`. Ask: how many stations does it take to make every gap at most `d`? A gap of length `g` is cut into pieces of at most `d` by `ceil(g / d) - 1` new stations. Add those up over all the gaps. If the total is at most `k`, then `d` works, and a smaller `d` might too. If not, `d` is too small.

A bigger `d` never needs more stations, so the smallest `d` that fits is the answer. Search `d` between 0 and the widest gap, and run 100 rounds. That is far finer than the one-millionth tolerance.

Walk through example 3, with `k` = 2. The gaps are 10, 12, 8, 11, 9, 8, 12, 9 and 11. At `d` = 11, the two gaps of 12 each need one station, and nothing else needs any, so the total is 2 and `d` works. At `d` = 10.9, each 12 needs two pieces, and each 11 needs two pieces, so the total is 4 and `d` fails. The answer is 11.

Time is O(n) per round, with a fixed number of rounds. Space is O(1).
