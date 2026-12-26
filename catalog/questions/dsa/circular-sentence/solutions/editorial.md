## Check every link once

The links between words are easy to see. The last one is easy to forget: the last word must lead back to the first.

The simple way is to split the sentence into a list of words. For each word, compare its last letter with the first letter of the next word, and let the last word look back to the first. This is correct, and it reads each character a fixed number of times. But the list copies the whole sentence, so it takes O(n) space for `n` characters.

We only ever look at the two ends of each word, and those ends are easy to find without a list. **Every space is a link.** The letter just before it ends one word, and the letter just after it starts the next. That finds every link but one. The wrap link, from the last word back to the first, has no space. Its two letters are the last and the first of the whole sentence.

So compare the last letter with the first. Then read the sentence once, and at each space compare the letters on its two sides. The picture below does this for `sentence = "pot tap"`. Watch what happens at the space.

<figure data-figure="walk"></figure>

If a pair differs, return `false` at once, because one broken link is enough. `"moon noon"` stops before the pass even starts: it ends in `n` and begins with `m`.

### Why it is correct

Two neighbouring words always have exactly one space between them. So the spaces give every link inside the sentence, and none twice. The wrap link is the only other one. All of them hold exactly when the sentence is circular.

A sentence of one word has no space, so only the wrap link is left. That is the rule we want: `"abca"` is circular and `"Aa"` is not. A single letter is both first and last, so it always matches itself.

The sentence never starts or ends with a space. So the letters before and after a space always exist, and the code never reads past either end.

### The traps

The first trap is to check the spaces and stop there. The picture below does this on `"ab bc cd"` and returns `true`. The answer is `false`.

<figure data-figure="missing-wrap"></figure>

The second trap is to make every letter lowercase first. The question treats `B` and `b` as different letters. The picture below shows `"ab Ba"` passing when it should fail.

<figure data-figure="case-blind"></figure>

### Cost

Each character is read once, and each space adds one comparison. That is O(n) time, the same as with a list of words. We save the list: only a few letters and one position are kept, so it takes O(1) space.
