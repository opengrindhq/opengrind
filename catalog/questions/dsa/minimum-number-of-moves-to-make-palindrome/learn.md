## Pattern

Pairing the two ends of a string, fixing one outside pair at a time and counting the adjacent swaps each pair costs.

## Key insight

The first letter needs a mirror: some other copy of the same letter. Bring the last copy to the far end, since it is the cheapest one to move. Once that pair is in place both ends are settled, so the problem shrinks to the middle. A letter with no other copy is the odd one, and it belongs at the centre.

## Questions that lead there

1. If you may only swap neighbouring letters, how many swaps does it take to move the first letter to the very end?
2. The first letter must mirror another copy of itself. Which copies could do that, and how far is each from the far end?
3. Which of those copies is cheapest to bring over? Does spending swaps on it hurt the letters you leave behind?
4. Once that outside pair sits in place, what is left? Does it look like the same problem, only shorter?
5. What if the first letter has no other copy? Where must it finish, and how many swaps is that from where it stands?
6. Without moving any letter by hand, how could you total the swaps for the whole run?

## Traps

- **Pairing with the nearest copy.** The nearest copy is the easiest to reach, so it looks cheapest. Ask: what does the nearest copy cost to bring out, and what does that do to the letters that remain? Let them run `far-partner-trap`.
- **Walking the odd letter to the far end.** Ask: in a palindrome, where does a letter with no partner sit? Let them run `lone-letter-front`.
- **Stopping after one pair.** Ask: once the outside pair is fixed, what is still unmatched? Let them run `three-pairs`.

## Prerequisites

- Moving one item past its neighbours, one swap at a time, and counting the swaps.
- What a palindrome is, and where its centre sits for odd and even lengths.
- Removing items from both ends of a list and tracking what remains.
