## Scan s once for each word

Take one word and walk through `s` with one pointer into the word. When the current letter of `s` is the letter the word needs next, move the pointer along the word. If the pointer reaches the end of the word, the word counts. Repeat for every word.

This is correct. But `s` is read once for every word, so the time is O(W · |s|), where `W` is the number of words. With 5,000 words and a string of 50,000 letters, that is far too slow.

## Search each letter's positions

Record where each letter sits in `s`, in order. To match a word, find the first position of its first letter. Then find the first position of its second letter after that one, and so on. Each search is a binary search on the sorted positions of one letter.

This is O(L · log |s|) time, where `L` is the total length of the words. It is much faster, but the search for each letter still costs a little.

## Bucket the words by the letter they wait for

Put each word in the bucket of its first letter. Now walk `s` once. At each letter, take the words in that letter's bucket. Advance each of them by one letter, and if it has finished, count it. Otherwise move it into the bucket of the letter it needs next.

On the first example, `s = mississippi` and words `miss, sip, pips, ssp, is`:

| Letter of s | Words that wait for it | What happens |
|---|---|---|
| m (index 0) | miss | miss moves on, now waits for i |
| i (index 1) | miss, is | miss now waits for s; is moves on, now waits for s |
| s (index 2) | miss, is, sip, ssp | miss moves on; is is done (count 1); sip moves on, waits for i; ssp moves on, waits for s |
| s (index 3) | miss, ssp | miss is done (count 2); ssp moves on, waits for p |
| ... | ... | ... |

Words that never finish, such as `pips`, simply stay in a bucket until the string runs out.

Each letter of `s` is read once, and each letter of each word moves from one bucket to another once. The time is O(|s| + L), and the space is O(L) for the buckets.
