## Compare each word with s using a table

The letters of a word can sit anywhere in `s`, with others in between. When a letter appears twice in `s`, it is not obvious which one to use.

The careful way is to count. How many letters can `s` and the word share, in order? This is their longest common subsequence. The word can be made exactly when that count is the whole word.

A table finds it. Each cell answers for one beginning of `s` and one beginning of the word. When the two last letters match, pair them and add one. When they differ, leave one out and keep the larger answer.

The picture below does this for the second example, `s = "abpq"`. Watch the last cell of each table: it must equal the length of the word.

<figure data-figure="tables"></figure>

Among the words that pass, keep the longest, and on a tie the one that comes first alphabetically.

Write `k` for the number of words, `n` for the length of `s` and `L` for the longest word. Each table has about `n` × `L` cells, so the time is O(k · n · L). At the limits that is a billion cells, which is too slow. Only two rows are kept at a time, so the space is O(L).

The table counts shared letters for every pair of beginnings. We only need a yes or no.

## Walk s once for each word

Read `s` from left to right and look only for the letter the word needs next. When it turns up, take it and move on to the next letter of the word. Delete every other letter.

Taking the first match is safe, because a later one would leave fewer letters of `s` for the rest of the word. The picture below walks the fourth example, `s = "bcdb"`. Watch the green letters: when they spell the word, it can be made.

<figure data-figure="walk"></figure>

The code keeps one position in `s` and one in the word, and both only move forward. This is called two pointers.

### Which words to walk

Some words lose before we read a letter of `s`. A word shorter than the best so far can't win. Neither can one that ties in length but comes later alphabetically. Skip both. The picture below takes the same example, one word at a time.

<figure data-figure="choose"></figure>

`cd` could be made from `s`, but we never need to know.

### Why it's correct

Suppose a word can be made using a later copy of some letter. Move that letter back to its first match. It still comes before the next letter of the word, because it only moved left. So if any way works, taking each letter at the first chance works too.

Every word is either walked or already beaten by the best so far. So the winner is never missed.

### The traps

Checking only that the letters are present ignores their order. On `s = "abc"` with the word `cab`, all three letters are there, but no `a` comes after the `c`. The answer is an empty string.

Keeping the first word found on a tie is wrong too. On `s = "mnop"` with `["pn", "nm", "op", "mp"]`, both `op` and `mp` can be made. `op` is listed first, but the answer is `mp`.

Check that the position is still inside the word before reading its letter. Once the whole word is found, there is no next letter.

### Cost

Each word costs at most one walk over `s`, plus a comparison with the best word. That is O(k · n + total length of the words) time. Beyond the word returned, only two positions are stored, so it is O(1) extra space.
