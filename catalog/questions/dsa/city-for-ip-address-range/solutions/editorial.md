## Check every range

Finding the right range looks easy: check that `ip` is not before the start and not after the end. The hard part is comparing two addresses at all.

They are strings, so the first idea is to compare them as text. The picture below tries that on `9.5.0.0`. Watch the coloured column, where the characters first differ.

<figure data-figure="as-text"></figure>

Text compares digits one by one, but an address is made of parts. So give each address one number that keeps the order. Read the parts from left to right, and at each one do `value = value * 256 + part`. The first part ends up multiplied by 256 three times, the second twice, and the third once.

<figure data-figure="to-number"></figure>

A part is at most 255. So the parts to the right can never add up to as much as one more in this part. That is why the numbers have the same order as the addresses.

Now go through the ranges and compare numbers. The picture below does it on the first example.

<figure data-figure="scan"></figure>

No range is skipped, and at most one can hold `ip`, so the first that does is the answer. If none does, return an empty string.

With `n` ranges this takes O(n) time and O(1) extra space. For one lookup that is as good as it gets, because any range could be the one.

**The last address counts.** Use `<=` at both ends. With `<` at the end, `query-equals-end` returns an empty string instead of `Cedarbrook`.

## Sort by start, then search

Suppose the same table answers a million lookups. Checking 100,000 ranges each time is 100 billion checks, and each lookup learns nothing from the one before.

Put the ranges in order of start, once. Take the last range that starts at or before `ip`. Ranges never overlap, so every earlier range ends before this one starts, and so before `ip`. Every later range starts after `ip`. Only this one range can hold it.

To find it, check the middle range.

- If it starts at or before `ip`, remember it and look only at later ones.
- If it starts after `ip`, look only at earlier ones.

Each check drops about half of the ranges left. This is called binary search. Watch the crosses in the picture below.

<figure data-figure="search"></figure>

### Why the end still matters

The search only looks at starts. The range it finds may end before `ip`, and then `ip` is in a gap. The picture below leaves out that check, on the test `gap-between-ranges`.

<figure data-figure="gap"></figure>

So compare `ip` with the end of the range you found. If that range ends first, no other can hold `ip`, and the answer is an empty string.

### Two more traps

**Nothing found.** `ip` can come before every start, or the table can be empty. Then `found` stays `-1`. Without a check for that, Python reads the last range, and `one-below-start` returns `Glenwood`.

**Numbers too big for 32 bits.** `255.255.255.255` becomes 4,294,967,295. A signed 32-bit integer stops at 2,147,483,647, so high addresses turn negative and `whole-space` fails. Use 64 bits in C++ and Java.

### Cost

Sorting takes O(n log n) time and the sorted ranges take O(n) space. For a single lookup this is more work than checking every range. The gain comes after that: each further lookup takes O(log n) time, at most 17 checks for 100,000 ranges.
