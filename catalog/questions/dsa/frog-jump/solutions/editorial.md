## Try every jump from every state

The frog has up to three choices at every stone, and no choice is always safe.

Taking the longest jump sounds good, because it gets furthest. The picture below runs that idea on stones 0, 1, 2, 4, 5, 7 and 8. The frog reaches 7 with a jump of 3, and the last stone is only 1 away. That jump is now too short to be allowed.

<figure data-figure="longest"></figure>

So try every choice. What the frog can do next depends on two things: the stone it is on, and its last jump. Call that pair a state. From each state, try the three allowed lengths, and go on from every one that lands on a stone. If a route gets stuck, go back to the last state still waiting.

Before the first jump, the last jump counts as 0. Then the lengths to try are -1, 0 and 1, and only 1 is a real jump. That is exactly the first-jump rule.

Step through the picture below. The arrows are the lengths tried, and an arrow into a wave lands in water. Under the river, each circle is a stone, and the number on the line into it is the last jump. Watch for the orange circles near the end.

<figure data-figure="every-jump"></figure>

This is correct, because no legal route is skipped. But two routes reached stone 5 with a last jump of 2, and everything after it was done twice.

With `n` stones, each jump can triple the routes, so the time is O(3ⁿ) in the worst case. The states waiting take O(n) space. On 2,000 close stones with no way across, it would never finish.

## For each stone, keep the jump lengths that can land there

How the frog got to a stone doesn't matter, only its last jump does. Two routes that agree on the stone and the last jump have the same future.

So give each stone a set: the lengths of the jumps that can land on it. A set keeps one copy of each length, so a second route with the same length adds nothing. Working out each state once like this is dynamic programming.

Go through the stones from left to right. Take each length in a stone's set, and try one less, the same and one more. When a try lands on a stone, add its length to that stone's set. A hash map from position to stone says at once whether there is a stone there.

Step through the picture below, on the same stones as before. Each step takes one length from one set, in purple, and writes to the blue one. Watch stone 5: the second route into it changes nothing.

<figure data-figure="sets"></figure>

The last stone's set is empty, so the answer is `false`. In the first example, a jump of 3 lands on the last stone, 9. Its set is not empty, and the answer is `true`.

### Why nothing is missed

Every jump goes forward. So when we get to a stone, every stone that could jump to it is done, and its set is complete. Each length in the set is then tried with all three next jumps, so every legal route is covered.

A length of 0 must never be added. The frog would land where it stands, and the same stone's set would change while we read it. Worse, it could then take a jump of 1 from any stone.

The next jump can also be shorter. On stones 0, 1, 3, 5, 8 and 10, the frog must follow a jump of 3 with a jump of 2. Code that tries only the same length or one more returns `false` there.

### Cost

Different lengths into one stone come from different stones. So a stone's set holds at most one length for each stone before it. That is at most about n²/2 states, with three tries each: O(n²) time and O(n²) space.

Close stones do far better. A last jump of `k` needs at least 1 + 2 + ... + k units of river behind it. So a stone at position `p` holds at most about √(2p) lengths.
