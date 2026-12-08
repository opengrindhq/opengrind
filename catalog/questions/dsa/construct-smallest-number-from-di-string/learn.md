## Pattern

A greedy choice that holds digits back and releases them in reverse order.

## Key insight

Each run of `D` letters needs its digits in falling order, and the smallest digits should come first. If you hold the digits in a pile as you walk along, the last one in comes out first. That gives exactly the falling run, and an `I` is the signal to let the pile go.

## Questions that lead there

1. Start with the all-`I` pattern. What is the smallest answer, and why can it not do better?
2. Take the pattern `D`, `D`. Which digit must come first? Which must come last?
3. Now take `I`, `D`, `D`. Where does the falling run start, and where does it end?
4. Hold digits while the letters say fall. What do you do when a rise comes?
5. What must happen to the digits still held when the pattern runs out?
6. Why is it safe to use only the digits 1 to n+1?

## Traps

- **Forgetting the last run.** Ask: "What happens to the digits still waiting when the pattern runs out?" Let them run `ends-in-d`.
- **Swapping neighbours.** Ask: "How far does one swap move a digit? How far does a run of D's need it to move?" Let them run `dd-then-i`.

## Prerequisites

- Loops over a string and its positions.
- Last-in, first-out order: pushing and popping.
- Why a greedy choice can be safe, at least informally.
