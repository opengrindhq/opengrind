## Two loops, one inside the other

Listing the substrings of a short string is easy. The hard part is being sure that none is missing and that no place is listed twice.

Two numbers settle it. A substring is set by its **start**, the position of its first letter, and its **end**, the position just after its last letter. In `xyx`, start 0 and end 2 give `xy`. So listing every substring means listing every pair of a start and a later end.

Two nested loops do that. The outer loop goes through each start. The inner loop goes through each end after it, and adds the substring between the two to the list.

The picture below runs this on `xyx`. Each cell is one pair: its row is the start, its column the end. Watch each row fill from its single letter up to the end of the string.

<figure data-figure="every-pair"></figure>

This is the brute force: it tries every pair. It is also the best we can do, because every pair belongs in the answer. There is no wasted work to remove.

### Why the list is right

- **Nothing is missing.** Every substring has a start and an end, so it has a cell, and the loops visit every cell.
- **No place is listed twice.** Each pair of start and end comes up once.
- **Nothing is empty.** The end begins one position after the start, so each substring has at least one letter. An empty string has no start at all, so the list stays empty.

### Equal texts still count

It is tempting to collect the substrings in a set. A set keeps equal texts once, but the task lists a substring once for each place. The picture below shows what the set drops on `aaa`.

<figure data-figure="lost-in-a-set"></figure>

The set returns 3 substrings, and the answer has 6. A list keeps them all, because it never compares texts.

### Mind the end

The end can equal the length of the string. If the inner loop stops one position early, `ab` gives only `a`, and both `ab` and `b` are lost.

In C++, `substr` takes a start and a length, not an end. So the code passes `end - start`.

### Cost

A string of `n` letters has `n` ends for start 0, `n - 1` for start 1, and so on down to 1. That adds up to `n × (n + 1) / 2` substrings. For 200 letters it is 20,100.

Copying a substring takes one step for each of its letters. All the substrings together have `n × (n + 1) × (n + 2) / 6` letters, about n³/6. So the time is O(n³), and the list takes O(n³) space. For 200 letters that is about 1.35 million letters, which is fine.

No method can be faster in the worst case, because the answer itself has that many letters to write.
