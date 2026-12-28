## Pattern

Add up a value for each key in a hash map, then take the largest entry with a rule for ties.

## Key insight

Each message belongs to one sender, so one pass can give every sender's full count. A message has one more word than it has spaces. After that, one comparison picks the winner: more words first, then the name that sorts last.

## Questions that lead there

1. Show `question`. Which rows belong to the same sender?
2. Could you name the winner after reading only half the messages?
3. How many spaces are in the first message? How many words? Is that always the pattern here?
4. You know the words in one message. Where do you put that number?
5. Show `totals`, then step through it. What happens when a sender comes back?
6. Who sent the most messages? Does that person have the most words?
7. The counts are final. What do you compare first, and when does the name matter?
8. Show `pick`, then step through it. Why does ana beat Omar?
9. Would the answer change if the table were read in another order?

## Traps

- **Counting messages, not words.** Ask: "Who should win, two short messages or one long one?" Let them run `messages-vs-words`.
- **Counting spaces as words.** Ask: "How many words are in a message with no space?" Let them run `example-4`.
- **Replacing the count instead of adding to it.** Ask: "What happens to ana's first message when the second arrives?" Let them run `example-4`.
- **Keeping the first name seen on a tie.** Ask: "Two senders have the same count. Which one does your code keep, and why?" Let them run `ones-tie`.
- **Giving the tie to the smaller name.** Ask: "Which end of the order does the question want?" Let them run `example-2`.
- **Treating Tom and tom as one person.** Ask: "Are these two names the same string?" Let them run `case-split`.

## Prerequisites

- Counting with a dictionary or map.
- Comparing two strings, and what ASCII order means for capitals and small letters.
