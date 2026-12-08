## Pattern

Count one thing per key in a single pass, then read off the keys whose count matches what you want.

## Key insight

A player's losses come from the matches where that player is the loser. One pass over the matches gives every player's loss count at once, so nothing needs to be rescanned.

## Questions that lead there

1. To decide one player's answer, which matches do you need to look at?
2. Doing that for every player means scanning the matches again and again. How many scans is that for 100,000 players?
3. In one match, whose count changes, and whose count stays the same?
4. Once every match is read, how do you find the players with 0 losses and with 1 loss?
5. Which players must still appear in the answer even though they never lost?

## Traps

- **Listing winners as unbeaten.** Ask: "Can a player win one match and lose another?" Let them run `winners-only-trap`.
- **Treating two losses like one.** Ask: "Should a player who lost twice be in the second list?" Let them run `all-lose-to-one`.
- **Leaving the lists in arrival order.** Ask what order the statement asks for. Let them run `unsorted-output`.

## Prerequisites

- Looping over a list of pairs.
- Counting with a dictionary, or any keyed table.
- Sorting a list of numbers.
