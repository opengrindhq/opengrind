## Split, change each word, and join

Nothing in this question is hard to compute. It is hard to get every small rule right at once: which letter moves, what happens to its case, and how many `a`s each word gets.

So look at what one word needs. Its first letter says which rule applies. Its place says how many `a`s to add. No other word matters, so we can finish one word before we look at the next.

That gives a short plan. Cut the sentence at its spaces and walk the words, counting places from 1. For each word:

1. If the first letter is a vowel, keep the word. Otherwise, move that letter to the end.
2. Add `ma`, then one `a` for each place up to this one.

Then join the changed words with single spaces.

The picture below runs this on `Owls hoot at night`. Watch the first letter: green stays where it is, and orange moves to the end. The brace counts the `a`s that come from the place.

<figure data-figure="change-word"></figure>

### Why it's correct

Each step applies the rules to one word and to nothing else. The words are changed in order, so the count is always the word's own place. Joining puts a space only between words, so none is left over at the end.

Three slips are easy to make:

- **Checking only lower-case vowels.** On `Ant Owl Ice` that moves the `A` of `Ant`, though a capital vowel is still a vowel.
- **Lowering the letter that moves.** In `Goat Latin Dog`, `Goat` must become `oatGmaa`, with its capital `G`.
- **Looking a word's place up in the list.** In `dog dog dog`, a lookup finds the first `dog` every time, so each one gets a single `a`. Count as you walk instead.

### Cost

The added `a`s are easy to miss when you work out the cost. The picture below counts them, one row for each word.

<figure data-figure="count-the-as"></figure>

With w words there are 1 + 2 + … + w of them, which is about w²/2. Everything else is copying the sentence's n characters and adding `ma` to each word. So the time and the space are O(n + w²).

A word and its space take two characters, so w is at most about n/2. In the worst case both are O(n²). That is still small here: 75 one-letter words fill 149 characters, and they add 2,850 `a`s.
