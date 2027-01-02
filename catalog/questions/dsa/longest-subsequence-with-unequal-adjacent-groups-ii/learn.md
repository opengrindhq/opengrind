## Pattern

Dynamic programming over positions: the longest chain ending at each word extends the longest chain ending at an earlier word, with a link kept to rebuild it.

## Key insight

Only a chain's last word decides which word may come next. So for each word, the longest chain ending there is all that later words need. Each word joins the longest chain among the earlier words that fit right before it.

## Questions that lead there

1. Show `question`. Can bat come right after cat? Can cot? Can ox?
2. With no cleverness, how would you find the longest pick? How many choices do 1,000 words give?
3. You have the chain cat, cot, and the next word is cog. Which words of the chain do you check it against?
4. Two chains end at the same word, one longer than the other. Could the shorter one ever be the better one to extend?
5. So what is worth remembering for each word?
6. Show `ending-here`, then step through it. Before each step, ask which earlier words may come right before the purple one, and whose chain it should join. Why does bog join cog and not bag?
7. Where does the answer end? Is it at the last word?
8. The lengths give only a count. What did we keep that gives the words back? Show `walk-back`, then step through it.
9. How many pairs of words are compared for 1,000 words, and what does one comparison cost?

## Traps

- **Keeping each word that fits.** Ask whether keeping a word now can shut out a longer chain. Show `greedy` and step through it. Let them run `first-fit-blocks`.
- **Looking back only one word.** Ask whether two picks have to sit side by side in the list. Let them run `skip-middle-word`.
- **Joining the nearest word that fits.** Ask whether the nearest one always has the longest chain. Let them run `example-4`.
- **Ending at the last word.** Ask whether the longest chain has to hold the last word. Let them run `example-4` and look at hat.
- **Forgetting the group rule.** Ask what happens when every word is in one group. Let them run `same-length-one-group`.
- **Comparing letters without checking the lengths.** Ask how b and ab compare if you stop at the shorter word. Let them run `short-words`.

## Prerequisites

- Nested loops over a list.
- Comparing two words letter by letter.
- Following links from position to position.
