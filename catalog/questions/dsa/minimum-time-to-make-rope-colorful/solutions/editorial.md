## Try every set of removals

Go through every subset of balloons. For each subset, take it off the rope and check that no two neighbours left next to each other share a colour. Among the valid subsets, keep the one with the least total time. The approach is correct, but there are 2^n subsets, so the time is O(2^n n) and the space is O(n). Only small ropes finish.

## Keep the costliest balloon in each run

Balloons only clash with neighbours of the same colour. So split the rope into runs: maximal stretches of one colour. Inside a run of length `k`, at least `k - 1` balloons must come off, and the runs do not affect each other. Leave the most expensive balloon in the run standing, because it is the one you least want to pay for. Take off all the others. Each run costs its total time minus its largest time.

Add those costs over all the runs. A single pass finds the runs, so the time is O(n) and the space is O(1).

Walk through example 1, `colors = "xxyzz"` with `needed_time = [2,6,5,3,4]`. The first run is `xx` with times 2 and 6. Its total is 8 and its largest is 6, so it costs 2. The run `y` has one balloon and costs 0. The run `zz` has times 3 and 4, total 7 and largest 4, so it costs 3. The answer is 2 + 0 + 3 = 5.
