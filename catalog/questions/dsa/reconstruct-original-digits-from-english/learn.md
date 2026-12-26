## Pattern

A frequency count, then solving by elimination. Count how many of each letter there are, then settle one digit at a time, in an order where only one unknown is left each time.

## Key insight

A letter settles a digit once every other word that has the letter is settled. Only zero has a z, so the z's settle zero at once. Two, four, six and eight each have such a letter too: w, u, x and g. After those five, the o's that zero, two and four don't use can only belong to one. Three, five, seven and nine follow in the same way.

## Questions that lead there

1. Show `question`. If you had these letters on paper tiles, how would you try to rebuild the words?
2. Show `took-one`, then step through it. All the letters of one were there. Why was it wrong to take it?
3. Does it matter where in the string a letter sits? So what is worth writing down?
4. A string has one z. What do you know for sure? Which other digits have a letter like that?
5. Show `settle`, then step through the first five steps. Ask for each count before it appears.
6. Now look at o. Which words have it, and which of those are settled already?
7. The second example has two o's. How many are explained, and what is left for one?
8. Which digits need another digit settled first? Why must five come before nine?
9. Step through the rest of `settle`. What do you do with the ten counts at the end?

## Traps

- **Settling a digit straight from a letter that other words have.** Ask where each o comes from when there are three zeros. Let them run `trap-zeros-scrambled`.
- **Taking whole words in order from zero.** Finding all the letters of a word doesn't prove the word was written. Let them run `trap-noentwi`.
- **Settling nine too early.** Its letter i is also in five, six and eight, so all three come first. Let them run `typical-all-digits`.

## Prerequisites

- Counting items with a hash map or a fixed-size list.
- Finding one unknown in a sum when the other parts are known.
