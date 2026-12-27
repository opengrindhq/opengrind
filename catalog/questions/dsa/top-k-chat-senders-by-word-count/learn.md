## Pattern

Count with a hash map, then rank the different senders with one sort key that holds both rules.

## Key insight

Each word has exactly one first character, so counting those gives the words, whatever the spaces do. Once every total is final, the key `(-total, name)` puts high totals first and settles ties by name. One sort then places every sender.

## Questions that lead there

1. Show `question`. Which rows belong to the same sender?
2. Could you name the top sender after reading only half the messages?
3. How many words are in the third text? How many spaces?
4. If spaces don't give the count, what does every word have exactly one of? Show `scan`, then step through it.
5. What do you have to remember from one character to the next?
6. You know the words in one message. Where do you put that number? Show `totals`, then step through it.
7. What does the empty message change? What if it were that sender's only one?
8. What order is the table in at the end? Is that the order the answer needs?
9. A sort puts small things first. How can a higher total become a smaller number? Show `rank`, then step through it.
10. When does the name matter?
11. Two senders had 2 words, but one place was left. Why did eva get it?

## Traps

- **Counting the pieces of a split.** Ask: "What is between two spaces that stand side by side?" Let them run `extra-spaces-trap`, then `empty-text`.
- **Ties left in the order first seen.** Ask: "Two senders have the same total. Which one does your code put first, and why?" Let them run `tie-first-seen-trap`.
- **Reversing the whole sort.** Ask: "The reverse fixes the totals. What does it do to the names?" Let them run `example-4`.
- **Counting messages, not words.** Ask: "Who wins, three short messages or two long ones?" Let them run `best-inside`.
- **Replacing the total instead of adding to it.** Ask: "What happens to the first message's words when the second arrives?" Let them run `repeat-sender`.
- **Leaving out a sender with no words.** Ask: "Is someone who sent only empty texts still a sender?" Let them run `example-3`.

## Prerequisites

- Counting with a dictionary or map.
- Reading a string one character at a time.
- Sorting with a key or a comparison of your own.
