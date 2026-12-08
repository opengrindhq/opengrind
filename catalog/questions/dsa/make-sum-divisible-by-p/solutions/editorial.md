## Try every run

Try every run of neighbouring values. For each one, check whether the values left over add up to a multiple of p. Skip the run that is the whole list, and keep the shortest run that works. There are about n² runs, so this takes O(n²) time and O(1) space. It is correct, but with 100,000 values it is far too slow.

## Match remainders of the running total

Let `r` be the total mod p. If r is 0, nothing needs to go. Otherwise, the run to remove must have a sum whose remainder is r.

Walk the list and keep the running total mod p. If the running total leaves remainder `a` after one position and `b` after a later one, the run between them has remainder (b − a) mod p. We want that to equal r. So at each position, look up the most recent earlier position whose running remainder is (current − r) mod p. The run between the two is a candidate. Keep the shortest candidate that is not the whole list.

The most recent position is the right one to keep. For a fixed end, a later start leaves a shorter run, and the most recent start with the right remainder gives the shortest candidate.

Take example 1, `nums = [4, 8, 3, 1]` with p = 5. The total is 16, so r = 1. The running remainders are 4, 2, 0 and 1 after each value. After the third value the remainder is 0, so we look for an earlier remainder of (0 − 1) mod 5 = 4. It sits after the first value, so removing `[8, 3]` is a candidate of length 2. After the last value the remainder is 1, so we look for remainder 0. The latest such position is after the third value, so removing `[1]` gives length 1, which is the answer.

Each position costs one dictionary lookup, so the time is O(n). The dictionary holds at most min(n, p) remainders, which is the space.
