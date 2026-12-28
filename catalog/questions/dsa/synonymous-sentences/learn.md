## Pattern

Build every answer one position at a time: keep a list of partial answers, and let each position extend all of them by each of its options.

## Key insight

What a word can become doesn't depend on the words before it. So each word multiplies the list of sentences by its number of different options, and every path of choices is one sentence.

## Questions that lead there

1. Show `question`. Which words of the sentence can change, and what can each one become? How many sentences does that make?
2. Why can `happy` not become `merry`?
3. Where would you look up a word's synonyms? If you read a pair once, how many notes do you make? Show `both-ways`, then step through it.
4. What are the options of a word that is in no pair?
5. How would you write it for a sentence of exactly two words? Why does that not work when the length can vary?
6. Say you have every sentence for the first two words. The third word has two options. What do you do with the sentences you have?
7. What must the list hold before the first word is read? Show `grow`, then step through it. What happens to the count at each step?
8. Pick any sentence of the answer. How many paths in the picture lead to it? What does that say about missing sentences?
9. Now the same pair is listed twice. What are the options of its first word? Show `listed-twice`, then step through it.
10. Would removing repeats at the very end be enough? What would it cost with one pair listed eight times?
11. Why does the finished list still need a sort?

## Traps

- **Returning the same sentence twice.** Ask: "What if the same pair is in the list twice?" Let them run `repeated-pair-trap`, then step through its picture.
- **Dropping repeats only at the end.** Ask: "How long does the list get before you clean it?" Let them count the sentences built for `repeated-pairs-long`.
- **Following a chain of synonyms.** Ask: "Cold is paired with chilly, and chilly with frosty. Can cold become frosty?" Let them run `chilly-pair`.
- **Noting a pair one way only.** Ask: "What if the sentence uses the second word of a pair?" Let them run `long-words`.
- **Losing the original word.** Ask: "Must every word change?" Let them run `min-pair` on options that hold only the synonyms.
- **Returning the build order.** Ask: "Which order did the sentences come out in?" Let them run `zebra-pear` without the sort.

## Prerequisites

- A map from a word to a list, and a set.
- Nested loops, and joining words into a string.
