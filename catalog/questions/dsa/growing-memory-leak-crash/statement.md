Two memory sticks have `memory1` and `memory2` free bits. A faulty program runs on them, and each second it needs one more bit than the second before.

At second `i`, counting from 1, the program needs `i` bits. It takes all of them from the stick with more free bits. If both sticks have the same amount, it takes them from stick 1. If neither stick has at least `i` free bits, the program crashes at that second and takes nothing.

<figure data-figure="question"></figure>

Return `[crashTime, free1, free2]`: the second at which the program crashed, then the free bits left on stick 1 and on stick 2 at that moment.

## Constraints

- `0 <= memory1, memory2 <= 2^31 - 1`
