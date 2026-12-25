Counting one letter is easy: read the string and add one at every match. The question wants all 26 letters, and most of them may not be in the string at all.

## One pass for each letter

Start with the count we know how to do. Take `a`, read the whole string and count its matches. Then do the same for `b`, and so on to `z`. Each reading of the string is one pass.

The picture below runs this on `banana`. Watch how often we go back to the front of the same word, and how many passes find nothing.

<figure data-figure="each-letter"></figure>

Every count is right, because each pass looks at every letter of the string. A letter that is missing keeps its 0.

**The cost.** There are 26 passes, and each reads all `n` letters, so the time is O(26 · n). For 10,000 letters that is 260,000 reads. The extra space is O(1), apart from the list we return.

## One pass for all the letters

During the pass for `a`, we also looked at every `b` and every `n`, and did nothing with them. If each letter we read could go straight to its own count, one pass would be enough.

It can. Keep one list of 26 counts, all starting at 0, in alphabet order. A place in this list is a slot: slot 0 is for `a`, slot 1 for `b`, and slot 25 for `z`. Letters are stored as number codes that run in the same order. So the code of a letter minus the code of `a` is its slot.

The picture below reads `banana` once. Watch the slot: each letter finds it by one subtraction, and only that count changes.

<figure data-figure="one-pass"></figure>

### Why it is correct

Each letter of the string adds one to its own slot and to no other. So when the pass ends, a slot holds exactly as many as its letter appears. A letter that never appears leaves its slot at 0, which is the count we want. The list is already in the order the question asks for.

### The traps

It is tempting to only mark which letters appear. The next picture puts the letters of `banana` in a set, which keeps one copy of each.

<figure data-figure="marked-once"></figure>

It returns 1 for `a`, and the answer is 3. The set knows that `a` appeared, but not how many times.

Two more slips are small and easy to miss:

- **Stopping at `y`.** There are 26 slots, numbered 0 to 25. Code that uses only 0 to 24 loses the `z` of `zebra`.
- **Counts that are too small.** One byte holds at most 255. For 10,000 letters `z`, a one-byte count wraps around and ends at 16. A normal integer has plenty of room.

### Cost

Each letter is read once, so the time is O(n): 10,000 reads where the first way needed 260,000. Since 26 is fixed, both ways grow in step with the string. This one does 26 times fewer reads. The 26 counts are the list we return, so the extra space is O(1).

People call this a frequency array: a fixed list with one count for each possible value.
