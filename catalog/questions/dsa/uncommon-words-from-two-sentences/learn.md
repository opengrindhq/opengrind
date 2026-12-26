## Pattern

Count how often each item appears across everything you were given. Then answer the question from the counts.

## Key insight

A word is uncommon when its count over both sentences together is one. That single number covers a word shared by the two sentences and a word repeated inside one, so neither needs a rule of its own.

## Questions that lead there

1. Show `question`. Which words appear exactly once here, and what rules out each of the others?
2. How would you check one word by hand? What would that cost for every word of two long sentences?
3. What if you handle one sentence at a time and keep the words that are there once? Show `each-alone`, then step through it. What went wrong with `star`, and why not with `sun`?
4. The rule speaks of the two sentences together. So what should you count over?
5. What could you write down while reading the words once, so you never search for a copy again?
6. Show `count-both`, then step through it. `sun` and `star` both reach two. Does it matter which sentence the copies came from?
7. A word has a count of one halfway through. Can you keep it already?
8. Show `keep-ones`, then step through it. Why can no uncommon word be missed, and why is none returned twice?
9. How much work is one pass over the words, and what does the map hold when no word repeats?

## Traps

- **Judging each sentence on its own.** Ask: "A word that is once in each sentence. How many copies is that?" Let them run `one-sided-trap`.
- **Turning each sentence into a set.** Ask what a set knows about how often a word appears. Let them run `repeated-in-one`.
- **Looking only at the first sentence's words.** Ask: "Can a word that is only in s2 be uncommon?" Let them run `only-first-trap`.
- **Searching the text for a word.** Ask whether the word cat is in the word concatenate. Let them run `substring-trap`.

## Prerequisites

- Splitting a string into words.
- A map from a word to a number, and what a lookup in it costs.
