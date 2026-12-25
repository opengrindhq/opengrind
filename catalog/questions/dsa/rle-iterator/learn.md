## Pattern

Walking a list of runs with a pointer that only moves forward, keeping how much of the current run is left between calls.

## Key insight

Compare what the call still wants with what the pair has left. If the pair has fewer, the call can't end there, so the whole pair goes in one step. If it has enough, the call ends there.

## Questions that lead there

1. Show `question`. The first call wants 3 elements. Which ones does it use up, and what does it return?
2. How would you do it with no cleverness at all? Show `element-steps`, then step through it.
3. How many steps is that when `n` is a billion?
4. Go back to the first call. It wants 3 and the pair of 7s has 2. Did we need to look at each 7 to know the call goes on?
5. So what two numbers does the call need to compare? Show `whole-pairs`, then step through it.
6. When the pair has enough, which value do we return, and what must the object remember for the next call?
7. What if the pair has exactly as many as the call wants? Show `exact-end-trap`, then step through it.
8. One call may pass many pairs. How many can all the calls pass together?

## Traps

- **Moving on when the request exactly fits a pair.** Ask: "Where is the last element this call used?" Let them run `trap-exact-run-end`.
- **Returning the value where the call starts.** Ask which element the call finishes on. Let them run `trap-first-value`.
- **Giving up at the first pair.** A call that wants more must carry on into the next pair. Let them run `trap-crosses-runs`.
- **Moving on only once.** One check, where a loop is needed, stops in a pair with a count of zero. Let them run `zeros-between`.

## Prerequisites

- Reading an array two entries at a time.
- A class that keeps its state between calls.
- Amortised cost: adding up the work of all the calls, not only the slowest one.
