## Try every jump from every place reached

The hard part is that the longest jump is not always the best one. A shorter jump may land on a bigger value.

So the simplest plan is to try them all. Keep a list of places to visit, and a set of places already seen. Both start with the first position.

Take a place off the list and try each jump length from it. Each new place goes into the set and the list. Seeing the last position means yes. An empty list means no.

The picture below walks `[1, 4, 0, 2]`. Shaded cells are the places seen so far. Below them are the places still waiting. Watch the shading grow until the goal is taken and visited.

<figure data-figure="visit"></figure>

It is correct, because every place you can reach gets visited. The set stops a second visit, but many jumps still land on places already seen. The worst case is many long jumps that never reach the goal.

Each place then retries almost the same stretch. That costs O(n²) time, about 50 million tries on the longest lists. The set and the list take O(n) space. We need a way to stop listing places one by one.

## Keep the furthest place reachable so far

Look at the shaded cells again. They form one unbroken block from the start. That always happens, because a long jump can be cut short to any length.

So if you can reach a position, you can reach everything before it. We don't need the set, only the far end of the block.

Call that end `reach`, and start it at 0. Walk forward through the indexes. At index `i`, you can stand there if `i` is not past `reach`. From there you can get as far as `i + nums[i]`, so raise `reach` if that is larger. Once `reach` covers the last index, the answer is yes.

The picture below walks `[1, 4, 0, 2]`. Shaded cells are within reach. Watch the big value stretch the block past the end.

<figure data-figure="reach"></figure>

The walk can also get stuck. If `i` is past `reach`, no earlier place covers it. No later place can help, because you can't get there to use it. So stop and answer no.

The picture below walks `[2, 0, 0, 5]`. Watch `reach` stay put while `i` moves past it.

<figure data-figure="stuck"></figure>

Skipping that check is a common mistake. On `[1, 0, 0, 5, 5]`, a 5 you can't stand on would then reach the end. Giving up at any zero is another. On `[2, 0, 1, 1]`, the first jump passes over the zero.

This is a greedy method: keep only the best reach, and never go back. Each index is visited at most once, so the time is O(n). Only a few numbers are kept, so the space is O(1).
