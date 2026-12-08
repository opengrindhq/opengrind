## Search spots by rounds, remembering the last jump

From spot 0, each jump leads to a new spot. Explore in rounds: the spots one jump away, then two, then three, and so on. The first round that reaches home gives the fewest jumps, so the search can stop there.

The rule about backward jumps means a spot alone is not enough to decide the next move. A bug that just jumped backward can only jump forward. So each state is a pair: a spot, and whether the jump that reached it went backward. A state is visited at most once, because the first time a state is reached is the cheapest.

The search stops at spot 6000. Every input value is at most 2000, so a trip that climbs much further is never the shortest one. Forbidden spots are checked for every landing, forward or backward, and no jump may land below 0.

There are at most 6001 spots and two flags for each, so the search does O(6000) steps and keeps O(6000) states. That is fast at these limits.

Walkthrough on the second example, `forbidden = [8, 4]`, `a = 2`, `b = 1`, `x = 3`.

- Round 0: spot 0.
- Round 1: forward to 2. Backward is off the line.
- Round 2: from 2, forward lands on 4, which is forbidden. Backward lands on 1, and that jump is allowed because the last jump was forward.
- Round 3: from 1, which was reached backward, only a forward jump is allowed. It lands on 3, which is home.

The answer is 3.
