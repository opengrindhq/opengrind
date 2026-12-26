## Sort a copy, then add the two ends

Adding two numbers is easy. The hard part is finding them, since the smallest and the largest can sit anywhere in the array.

The direct way is to sort a copy. The smallest number is then first and the largest is last, so add the two ends.

The picture below does it on the first example, `arr = [4, 1, 9, 2]`.

<figure data-figure="sorted"></figure>

Sorting `n` numbers takes O(n log n) time, and the copy takes O(n) space. That is quick enough for 100,000 numbers. But the sort put every number in its place, and we needed only two of them.

## One pass, keeping the smallest and the largest so far

Read the numbers once and remember two: the smallest so far, `lo`, and the largest so far, `hi`. Think of them as two lines with a band between them. A number inside the band has a smaller and a larger number in the array, so it can be neither. We can forget it for good.

The picture below runs it on the same array. Watch the two lines: only a number outside the band moves one.

<figure data-figure="band"></figure>

### Why it's correct

After the first number, `lo` and `hi` are both that number, which is right for an array of one. Each new number `x` leaves three cases:

- Below `lo`, it is the new smallest.
- Above `hi`, it is the new largest.
- Between them, or equal to one of them, it changes nothing.

So `lo` and `hi` are right after every number, and after the last one they are right for the whole array. If all the numbers are equal, both stay at that number and it counts twice.

`x` can't be below `lo` and above `hi` at once, because `lo` is never above `hi`. That is why one `else if` is enough.

### Where it goes wrong

It is tempting to start `lo` and `hi` at zero. The picture below tries that on the test `all-negative`.

<figure data-figure="band-from-zero"></figure>

With only positive numbers, the blue line is the one stuck at zero. The first example catches that. Start both at the first number, which is really in the array.

Two more slips are caught by the tests:

- **Leaving out the first number.** In `min-first-trap`, `[1, 5, 3]`, the first number is the smallest. A search that begins at the second number misses it.
- **Starting at infinity but keeping the `else`.** Some start `lo` at plus infinity and `hi` at minus infinity. The first number then sets only `lo`. In `falling`, every number is a new smallest, so `hi` is never set. With that start, use two separate `if`s.

### Cost

Each number is read once and compared at most twice, so the time is O(n). We keep two numbers however long the array is, so the space is O(1). One detail: `arr[1:]` in the Python code makes a copy to skip the first number. Loop over positions instead if that space matters.

The sum stays between -2,000,000,000 and 2,000,000,000, so it fits in a 32-bit integer.
