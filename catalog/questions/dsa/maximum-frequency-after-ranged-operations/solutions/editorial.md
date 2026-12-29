## Count every target by scanning

We want many elements to share one value. Call that value the target. The hard part is that the target can be any integer, even one that isn't in the list.

Start with one fixed target. Elements already equal to it are free. Any other element within `k` of it needs one operation. The rest can't get there. So the target's total is:

`equal + min(num_operations, others within k)`

If operations are left over, they add 0 and change nothing.

### Which targets to try

Trying only the numbers in the list looks natural. It fails on `nums = [1, 3]` with `k = 1` and two operations.

<figure data-figure="only-listed"></figure>

Trying every integer is far too many, since the numbers go up to a billion. The picture below cuts them down. Each number gets a bar, from `k` below it to `k` above it.

<figure data-figure="slide-left"></figure>

Take a target that is not in the list. No element is equal to it, so only the bars over it count. Slide it left to the nearest place where a bar starts. No bar is lost, so the total can't drop.

That leaves two kinds of target: each number, where equal elements are free, and each bar's start, `k` below a number. Sliding right to a bar's end, `k` above a number, works just as well. The code tries both ends, which is harmless.

### Scan the list for each one

Now run every target on the first example, where `k` is 3 and there is one operation. Watch target 7. Three numbers are in reach, but one operation moves only one of them.

<figure data-figure="scan"></figure>

There are up to `3n` targets, and each one reads all `n` numbers. That is O(n²) time. For 100,000 numbers it is about 30 billion distances, which is too slow. The targets take O(n) space.

## Sort, then search each window

The scan reads every number just to count the ones in reach. Those numbers all lie between `target - k` and `target + k`. We call that stretch the target's window.

In a sorted list, the numbers in a window stand side by side. So we don't need to read them. We need only two positions: `first`, where the window's numbers begin, and `past`, just after they end. The count is `past - first`.

Binary search finds each position by halving the list. Two more searches count the elements equal to the target. The totals are the same as before, and no row reads the whole list.

<figure data-figure="search"></figure>

### Why it's correct

Sorting changes the order of the elements, and a frequency doesn't depend on order. For each target, the searches give the same counts as the scan. We have already seen that no target we skip can do better.

### The traps

**Forgetting the operations limit.** Being in reach is not enough. In the first example three numbers can reach 7, so counting them all gives 3. The answer is 2.

**Counting equal elements twice.** They are inside the window too. Subtract them before applying the limit. On `[5, 8, 8, 2]` with `k = 0` and three operations, counting the 8s twice gives 4 instead of 2.

**Dropping the numbers themselves as targets.** On `[6, 6, 6, 6]` with `k = 2` and one operation, targets 4 and 8 each gather one element. Target 6 already has all four.

**32-bit integers.** A target can be 2 billion, so its window can end at 3 billion. That is past the 32-bit limit, so the window's ends need 64 bits.

### Cost

Sorting takes O(n log n) time. Then up to `3n` targets each make four binary searches of O(log n) steps. The total is O(n log n). The sorted copy and the targets take O(n) space.
