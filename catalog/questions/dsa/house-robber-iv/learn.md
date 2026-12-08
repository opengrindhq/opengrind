## Pattern

Search over the answer itself: guess a limit, then check whether it is achievable with a simple scan.

## Key insight

A bigger limit can only help the robber. So "can the robber reach k houses under this limit?" flips from no to yes once as the limit grows. Find that flip point with a search, and let a greedy scan answer each yes-or-no question.

## Questions that lead there

1. Could you try every set of houses? How many sets are there for 100,000 houses?
2. If the robber is limited to houses under some amount, does a bigger amount ever make the job harder?
3. Once a limit works, what can you say about every limit above it?
4. For a fixed limit, which house should the robber take first? Why is taking it never a loss?
5. After taking a house, which other house is ruled out?
6. Can you search for the flip point without testing every possible limit?

## Traps

- **Forgetting the neighbours.** Ask: "Can the robber take both of two houses that touch?" Let them run `adjacent-ones-trap`.

## Prerequisites

- Binary search over a range of integers.
- Greedy choices, and why a locally safe choice can be globally safe.
