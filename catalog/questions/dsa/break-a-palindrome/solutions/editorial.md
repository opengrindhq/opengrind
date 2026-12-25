## Try every single change

Breaking the word is easy: almost any change does it. The hard part is choosing the change that gives the smallest word.

The simplest way is to try them all. Take each position, put each of the other 25 letters there, and keep the result if it no longer reads the same both ways. Return the smallest word kept.

The picture below runs this on `xyx`. Each step shows the smallest word that a change at one position can give. Watch the first and last rows: both turn an `x` into `a`, but the earlier change wins.

<figure data-figure="every-change"></figure>

No change is skipped, so the answer is right. But 1,000 letters give 25,000 words to build, and each one is checked letter by letter. That is O(26 n²) time and O(n) space.

## Scan the first half for the first letter that is not a

Two words are compared at the first place where they differ. So a letter that goes down early beats anything that happens later. We want the earliest letter that can go down, and we want it to go all the way to `a`.

How far do we have to look? A palindrome is made of pairs of equal letters, as the picture below shows.

<figure data-figure="partners"></figure>

If a letter on the right can go down, its partner on the left can too, and it comes earlier. The middle letter of an odd word has no partner, so changing it never breaks the palindrome. Only the left half is left to scan.

Go through it from the left, skip every `a`, and turn the first other letter into `a`. The picture below does this on `aabcbaa`.

<figure data-figure="scan"></figure>

Taking the first change that helps, and never looking back, is called a greedy choice.

### When the left half is all a

Then the right half is all `a` too, and no change that works can make the word smaller. Some `a` has to go up. Raise the last letter, because a later difference does less harm, and raise it only to `b`.

<figure data-figure="all-smallest"></figure>

### Why it's correct

Suppose the scan turns position `i` into `a`. Its partner keeps its old letter, so the pair no longer matches. Every letter before `i` is already `a`, so no word can be smaller before that point. At `i` itself, nothing is smaller than `a`.

The trap is the middle letter. On `aaabaaa`, a scan of the whole word turns the `b` into `a` and returns `aaaaaaa`, which is still a palindrome. The right answer is `aaabaab`.

A word of one letter is all middle. No change can break it, so the answer is the empty string.

### Cost

The scan looks at no more than half the letters, and building the result copies the word once. That is O(n) time. The copy takes O(n) space.
