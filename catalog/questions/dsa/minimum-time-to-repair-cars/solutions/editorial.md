## Check every minute in turn

Start at minute 0 and move up one minute at a time. At each minute, count the cars that all the mechanics have finished. A mechanic of rank `r` has finished `n` cars once `r * n * n` minutes have passed, so the cars done by minute `t` for that mechanic is the whole part of the square root of `t / r`. Stop at the first minute that covers every car.

This is correct, but the answer can reach 10^14 minutes, so it is far too slow.

## Hand out cars one at a time

Give each car to the mechanic who would finish it soonest. Keep a heap of each mechanic's finish time if they took one more car. Pop the smallest, give that mechanic the car, and push their new finish time back. The answer is the largest finish time handed out, which is the last one. This is correct and fits the limits, but it costs about cars times log(mechanics) and handles one car per step.

## Search over the number of minutes

If the crew can finish every car in `t` minutes, it can also do it in any longer time. So the answer is the smallest `t` that works, and the smallest `t` can be found by halving a range.

To test a time `t`, count the cars done. Each mechanic finishes the largest `n` with `r * n * n <= t`. Mechanics that share a rank are counted together, and only 100 ranks exist, so each test costs about 100 steps.

Walk through example 1, ranks `[3, 1]` and 4 cars. At `t = 8`, the rank 3 mechanic finishes 1 car and the rank 1 mechanic finishes 2 cars: 3 in all, not enough. At `t = 9`, the counts are 1 and 3, which is 4 cars, enough. The answer is 9.

The search does about log(answer) tests, and each test is O(100) after grouping. Overall it is O(n + log T) time, where T is the largest guess, and O(1) extra space.
