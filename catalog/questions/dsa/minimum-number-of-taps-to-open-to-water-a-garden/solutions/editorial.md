## Scan every tap at each step

Keep the furthest point watered so far, starting at 0. Each step, look at every tap whose watered stretch starts at or before that point. Take the furthest end among them and open that tap. Stop when the garden is covered, or when no tap goes further, which means the answer is -1.

This is correct, because the best tap for the next step is always one that starts inside the watered part. But each step rescans all `n + 1` taps. With many taps opened, that adds up to O(n × k) time, where `k` is the number of taps opened. It uses O(1) space.

## Best end for each start, one sweep

The rescanning can be avoided. For each start point, record the furthest end of any tap that starts there. Then move forward once through the start points, keeping the best end seen so far. Whenever the watered part runs out, open the best tap found so far and extend the part to its end.

Why it works: every start inside the watered part is visited once, and the best of them is exactly the tap the scanning version would pick. Taps that start past the watered part are not used until the sweep reaches them.

On the example `n = 6`, `ranges = [2, 0, 1, 0, 2, 0, 0]`, the best end for each start is: start 0 gives 2 (tap 0), start 1 gives 3 (tap 2), start 2 gives 6 (tap 4). The sweep begins with 0 watered. Start 0 has best end 2, so open tap 0 and water up to 2. Starts 1 and 2 are now inside the watered part, with best ends 3 and 6. Take 6 by opening tap 4. The garden is covered with 2 taps.

Complexity: one pass to fill the best ends and one pass to sweep, so O(n) time and O(n) space.
