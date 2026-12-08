## Pattern

Answer many queries about the first building to the right that clears a height bar. Sweep from the right, and keep only the buildings that could be an answer.

## Key insight

When Alice's building is not shorter than Bob's, they must both reach a building to the right of Bob's that is taller than Alice's. During a sweep from the right, the only candidates are buildings taller than everything between them and the sweep. Those stay in a stack, and each query searches it for the first entry taller than its bar.

## Questions that lead there

1. For one query, when does Bob's building already answer it?
2. If Alice is shorter than Bob, where can they meet, and why?
3. If Alice is at least as tall as Bob, which building can both of them reach, and what must it be taller than?
4. Among the buildings to the right of Bob, which ones could be the leftmost answer? Can a building behind a taller one ever be the answer?
5. If the candidates form a stack, how could you find the first one taller than the bar quickly?

## Traps

- **Looking only at Alice's bar.** Ask: "If Alice can step straight onto Bob's building, does she need to go any further?" Let them run `direct-move-trap`.
- **Looking only at the nearest taller building.** Ask: "What if that building is not tall enough for Alice?" Let them run `nearest-taller-trap`.

## Prerequisites

- Monotonic stacks, or a sweep that keeps a list of candidates.
- Binary search over a sorted list.
