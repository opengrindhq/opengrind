## Scan the stack on every pop

Keep every pushed value in a list, in push order. On each pop, count how often each value appears, find the highest count, and remove the last value in the list that has that count. The last one is the one nearest the top.

This follows the rule exactly, so it's correct. But each pop reads the whole list, and a test with about 20,000 calls makes that many scans. It's too slow for the time limit. O(n) time per pop.

## A stack for each frequency

Keep two things. The first is `count[v]`, how many times `v` is in the stack now. The second is `groups[f]`, a stack of the values whose count reached `f`, with the newest on top. Also keep `max_count`, the highest count in use.

- **Push `v`:** raise `count[v]` by one, to `f`. Put `v` on top of `groups[f]`. If `f` is above `max_count`, it becomes the new maximum.
- **Pop:** take the top of `groups[max_count]`. That value is the most frequent one, and among the most frequent it is the newest. Lower its count by one. If `groups[max_count]` is now empty, lower `max_count` by one.

The popped value's older copies sit in lower groups, which is right: they still count at the lower level. Every call does a few hash-map and stack operations, so the time is O(1) per call and the space is O(n).

Walk through the first example. Push 2, push 1, push 2. Then `count[2] = 2` and `count[1] = 1`. `groups[1] = [2, 1]` and `groups[2] = [2]`, and `max_count = 2`. The first pop takes `groups[2]`, which gives 2. Now `groups[2]` is empty, so `max_count` drops to 1. The second pop takes the top of `groups[1]`, which is 1.
