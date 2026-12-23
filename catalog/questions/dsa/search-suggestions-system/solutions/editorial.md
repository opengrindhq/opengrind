## Filter and sort for every letter

Every letter typed needs a new list, and the matching names can sit anywhere in the input. The simplest way is to look at all of them. For each letter, check every name, keep the ones that start with the typed text (the prefix), sort them, and show the first three.

The picture below types the word from the fourth example. Watch the row of names: it is read in full at every step.

<figure data-figure="check-all"></figure>

This is correct, because no name is skipped. But with `m` letters typed and `n` names, it makes `m` full passes and up to `m` sorts. That is O(m · n log n) name comparisons in the worst case. The limits here are small enough for it to pass. The waste is still plain: the order of the names never changes, yet we sort again for every letter.

## Sort once, binary search each prefix

Sort all the names once, before the first letter. In alphabetical order, names that begin with the same letters sit side by side. So the matches for any prefix form one block, already in the order we must show.

Where does the block start? A name that starts with `pl` is never smaller than `pl`, because a longer word comes after its own beginning. And no other name can come between `pl` and its matches. So the block, if there is one, starts at the first name that is not smaller than the prefix.

From there, read down. Stop after three names, at the first name that doesn't match, or at the end of the list. The picture below does this for each letter. Watch where `start` lands and what ends the reading.

<figure data-figure="block"></figure>

### Find the start by halving

Reading from the top to find the start would be slow. Binary search does it by halving. Compare the prefix with the middle name. If the middle name is smaller, so is everything before it. If it isn't, nothing after it is smaller either. Either way, one look settles about half of the names still open.

The picture below runs one search for each letter typed. Orange names are smaller than the prefix, and blue names are not. The first blue name is the start.

<figure data-figure="halve"></figure>

Each search ends with `lo` and `hi` on the same position. If every name is smaller than the prefix, that position is one past the end, and nothing is read. Python's `bisect_left` and C++'s `lower_bound` do this same search.

### Why the check matters

The search returns the first name that is not smaller. It doesn't promise a match. With the names apple, bark and cat, the prefix `b` lands on bark. Taking three names from there without checking would show bark and cat, but cat doesn't start with `b`. The hidden test `trap-unchecked-next` catches this. So test every name before showing it.

### Cost

Sorting takes O(n log n) name comparisons, once. Each letter then takes O(log n) for the search and at most three more names to read. So the total is O(n log n + m log n) comparisons. One comparison reads letters until the two texts differ, so long names that begin alike cost more.

The sorted list takes O(n) space, since it can point to the names and not copy their letters. The prefix takes O(m). That is O(n + m) beyond the answer.
