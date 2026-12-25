## Pattern

Counting with a hash map: one pass adds to a count for each key, then a second look picks the keys whose count fits.

## Key insight

One match adds one loss to one player and changes nobody else's losses. So a single pass over the matches gives every player's total, as long as winners get an entry too.

## Questions that lead there

1. Show `question`. Player 1 beats 6 in the fourth match. Can you put player 1 in a list yet?
2. What one number about a player decides which list they belong in?
3. How would you find that number for one player, with no cleverness? Show `scan-each`, then step through it.
4. How many matches would be read that way for 100,000 players and 100,000 matches?
5. Look at one match alone. Whose losses change, and whose stay the same?
6. So what could you keep while reading each match only once? Show `count-pass`, then step through it.
7. Player 4 never loses. How do we still know at the end that player 4 took part?
8. All the counts are final. How do you get both lists in increasing order? Show `read-counts`, then step through it.
9. Which part of this costs the most time, the pass or the sort?

## Traps

- **Giving only losers an entry.** Ask: "Where does a player who never loses show up?" Let them run `example-1`.
- **Listing every winner as never beaten.** Ask: "Can a player win one match and lose another?" Let them run `winners-only-trap`.
- **Putting anyone with a loss in the second list.** Ask: "Where does a player who lost three times go?" Let them run `all-lose-to-one`.
- **Leaving the lists in the order players were met.** Ask what order the statement wants. Let them run `unsorted-output`.

## Prerequisites

- Looping over a list of pairs.
- Storing and updating a value under a key in a hash map.
- Sorting a list of numbers.
