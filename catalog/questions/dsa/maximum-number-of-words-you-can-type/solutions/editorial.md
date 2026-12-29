## Compare each letter with every broken key

A letter that works proves little about its word. With `o` broken, `go` starts well and still can't be typed. A word counts only once its last letter has passed.

So check every letter. Split the text into words. Compare each letter of a word with the broken keys, one after another. If one matches, the word is out, and we stop reading it. If no letter matches, count the word once.

The picture below runs this on the text `we go up in`, with `x`, `o` and `u` broken. Watch how many cells a letter that works fills.

<figure data-figure="every-key"></figure>

It follows the rule directly, so it is correct. A letter that works is compared with every broken key. For `n` characters and `b` broken keys, that is O(n · b) time. The most it can cost here is 10,000 × 26, or 260,000 comparisons, which is fast enough. The list of words takes O(n) space.

The waste is in the repeats. The broken keys never change, yet we read them again for each letter.

## Mark the broken keys once

We only ask one thing about a letter: is its key broken? If the broken keys are marked before we start, one look at the letter's own key answers that.

The picture below runs the same text. The three broken keys are red from the start. Watch what each step looks at: one key, however many are broken.

<figure data-figure="marked-keys"></figure>

In code, the marks are a set of the broken letters. A set tells you whether it holds an item in constant time on average. In C++ and Java, 26 true-or-false flags do the same job, one for each letter.

### Why it's correct

A word is dropped only when one of its letters is broken, and then no other letter can save it. That is also why we can stop there. A word is counted only after all its letters were looked up and found working. Each word is judged on its own, so nothing carries over to the next one.

Four near-misses break it:

- Testing a word only when a space follows it. The last word has no space after it. On `ab cd` with `x` broken, this returns 1 instead of 2.
- Checking only the first letter. In the picture, `go` would count.
- Taking one away for each broken letter. The word `box` with `b` and `x` broken would give -1 instead of 0.
- Putting the words in a set. On `aa bb aa`, the second `aa` would be lost, and the count would be 2 instead of 3.

### Cost

Marking the keys takes `b` steps. After that, each letter is looked up at most once. The time is O(n + b), and `b` is never more than 26. The list of words takes O(n) space, and the marks take room for at most 26 letters.
