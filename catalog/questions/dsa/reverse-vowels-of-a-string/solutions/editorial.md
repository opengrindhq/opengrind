## Collect the vowels, reverse them, put them back

Reversing a whole string is easy. Here only some of the characters may move, and the rest must stay exactly where they are.

So take the moving ones out. Copy the vowels into a list and reverse that list. Then read the string again from the left and build the answer:

- A character that is not a vowel is copied to the same place.
- A vowel's place gets the next vowel from the backwards list.

The picture below does this on `Equation`. Watch the backwards list: it is only used when `i` lands on a blue place.

<figure data-figure="refill"></figure>

This is correct, because the first vowel place gets the last vowel, the second gets the second-to-last, and so on.

The string is read twice, so this is O(n) time. The list can hold as many vowels as the string has characters, so it takes O(n) extra space. Can we do without the list?

## Swap vowels from both ends

Look at the first vowel and the last vowel. The first belongs where the last one is, and the last belongs where the first one is. They want each other's places, so they can trade directly.

After that trade, both are finished. The vowels between them are the same task again, only smaller.

To find each pair, keep one position at each end of the string, `left` and `right`:

1. Move `left` forward until it is on a vowel.
2. Move `right` back until it is on a vowel.
3. If they have not met, swap the two vowels and move both one place inward.

Stop when `left` and `right` meet or cross. This is called two pointers.

The picture below runs it on the same word. Watch the green grow from both ends: nothing in it is ever touched again.

<figure data-figure="swap-ends"></figure>

### Why it is correct

Outside `left` and `right`, every vowel has already been swapped into its final place. So when both stop, they are on the first and last vowels still waiting, which are partners. If they meet on a vowel, it is the middle one, and it stays.

Three details matter:

- **Capitals are vowels too.** Miss one, and the others can be paired wrongly. The picture below shows that version going wrong.
- **Each end skips on its own.** Suppose `left` is on a consonant and `right` is on a vowel. Only `left` may move. In `gate`, moving both walks past the `e` without swapping it, and the word comes back unchanged.
- **The skipping must stop when the ends meet.** In `Rhythm` there is no vowel to stop on. Without that check, `left` runs off the end of the string.

<figure data-figure="missed-capital"></figure>

### Cost

`left` only moves forward and `right` only moves back, so together they pass each character at most once. Checking for a vowel is a look at ten letters. That is O(n) time.

The swaps happen inside one array of characters, with only the two positions stored beside it. So this is O(1) extra space beyond that array. In a language where a string can't be changed, making the array is itself an O(n) copy.
