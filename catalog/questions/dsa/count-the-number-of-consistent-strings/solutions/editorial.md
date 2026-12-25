## Check each letter

One allowed letter proves nothing about a word. In the first example, `xa` starts with an allowed `x`, but its `a` rules it out. So a word is good only once its last letter has passed.

That gives a direct check. Take each word, and search `allowed` for each of its letters. If a letter is not found, the word is not good, and we stop reading it. If every letter is found, count the word once.

The picture below runs this on the first example. Watch what happens after the `x` of `xa`.

<figure data-figure="each-letter"></figure>

The check follows the rule word for word, so it can't be wrong. Its time is O(N · A), where `N` is the total number of letters in the words and `A` is the length of `allowed`. The words hold at most 100,000 letters, and each search looks at up to 26. That is 2.6 million steps at most, which is fast enough here. The extra space is O(1).

The waste is in the search. We look through the same allowed letters again for every letter we read.

## Compare all letters in one step

There are only 26 letters, so we can write down once which ones are allowed. Then no search is needed.

### Turn letters into flags

Give each letter a flag: 1 if it is there, 0 if not. The 26 flags are the bits of one number, with `a` as the lowest bit. A number used this way is called a bitmask. We build one for `allowed`, then one for each word.

The picture below uses the words `ac`, `ba` and `cc`, with `a` and `b` allowed. Watch what the second `c` of `cc` does to the row.

<figure data-figure="letter-flags"></figure>

### Compare the two rows

A letter breaks the rule when its flag is 1 for the word and 0 for `allowed`. One line finds all such letters together: `outside = word_bits & ~allowed_bits`. The `~` turns every flag of `allowed` over, so 1 now means "not allowed". The `&` keeps a flag only where both numbers have a 1. The word is good exactly when `outside` is 0.

<figure data-figure="outside-flags"></figure>

### Why it's correct

Every letter of the word sets its flag, so no letter is missed. If one of them isn't allowed, its flag stays 1 in `outside`. If all are allowed, nothing is left there. Repeats don't matter, because the rule only asks which letters appear.

Four near-misses break it:

- Checking only the first letter. With `a` and `b` allowed, `abz` would count.
- Counting a word that shares some letter with `allowed`. In the picture, `ac` shares `a`, but it isn't good.
- Asking for the two rows to be equal. A good word may leave out allowed letters, as `xx` does in the first example.
- Keeping the flags of the previous word. After `xa`, the `a` flag would stay 1, and `zyx` would fail too.

### Cost

Reading `allowed` and the words once takes O(N + A) time, and each comparison is one step. The space is O(1): a few numbers, however many words there are.

What this saves is the search, up to 26 looks for each letter. It still reads every letter, even after one that isn't allowed. A set of the allowed letters saves the search as well, and can stop early. The flags do it with one number and one comparison for each word.
