## Compare every pair of words

The words can all look different, even the normal ones. `bcd` and `xyz` share no letter, yet both step forward by 1 and then by 1 again. So comparing letters tells us nothing. We need to compare gaps.

First turn each word into its gap list. Give every letter its place in the alphabet, then subtract each place from the next. The picture below does this for the words of the first example. Watch for the lists that come out the same.

<figure data-figure="gap-lists"></figure>

Now find the list that stands alone. The simplest way is to compare each word's list with every other word's.

At least two words are normal, because there are at least three words and only one is odd. So every normal word has a match. The odd word has none.

In the picture below, each step fills one word's row. Watch for the row with no green cell.

<figure data-figure="every-pair"></figure>

This is correct, because no pair is skipped. But the work grows with the square of the number of words. With `n` words of `m` letters, it takes O(n² · m) time. The gap lists take O(n · m) space.

## Count the gap patterns

Comparing in pairs asks the same question again and again. Once we know how many words have the list 1, 1, every word with that list is settled. So count the lists, not the matches.

Keep a table from each gap list to the number of words that have it. Such a table is called a hash map: it finds a key's entry in one lookup, however many keys it holds. The key here is the whole gap list.

Each word then needs one lookup. The picture below counts the first example. Watch `bdf` open an entry of its own.

<figure data-figure="count"></figure>

The counts are ready, but the table holds gap lists, and we must return a word. So go through the words once more and look up each one's list.

<figure data-figure="pick"></figure>

### Why it's correct

Two words land on the same entry only when their whole gap lists are equal. The normal list is shared by at least two words, so its count is at least 2. The odd word's list belongs to it alone, so its count is 1. Exactly one word can pass the check.

### The trap

It is tempting to skip the counting. Take the first word's list as the normal one, and return the first word that differs. That fails when the first word is the odd one.

On `words = ["mno", "aaa", "bbb"]`, the first list is 1, 1. The next word, `aaa`, has 0, 0, so this version returns `aaa`. But `bbb` has 0, 0 as well, so the odd word is `mno`. A difference between two words doesn't say which of them is odd.

Keep the sign of each gap, too. `cba` steps by -1 and -1, while `xyz` steps by 1 and 1. Without the signs the two lists would look the same.

### Cost

Building a word's gap list reads its `m` letters, and looking the list up reads its `m - 1` gaps. We do this for `n` words, so the time is O(n · m). The lists and the table hold at most `n` lists of `m - 1` gaps, so the space is O(n · m).
