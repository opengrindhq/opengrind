## Pick the value for each place

The list needs two orders at once. The odd values go down, the even values go up, and at the start they are mixed together. No plain sort of the whole list gives that.

Still, for any two values we can say which one goes first. An odd value goes before an even one. Of two odd values, the larger goes first. Of two even values, the smaller does.

That is enough for a simple method. Fill the list from the front. For each place, scan the values not placed yet, pick the one that goes before all the others, and swap it in. The picture below does this on the first example.

<figure data-figure="pick-places"></figure>

This is **selection sort** with our own rule for which value goes first. It is correct, because each place gets the right value of those left. But it scans the rest of the list once per place. With 100,000 values that is about 5 billion comparisons, so O(n²) time. It needs O(1) extra space.

## Gather the odd values, then sort each half

The rule mixes two questions: is the value odd, and how large is it? The first one is much cheaper to answer. One look at a value tells us which group it belongs to, with no comparing.

So settle the groups first. Once every odd value is in front of every even one, no value has to change group again. What is left is two ordinary sorts.

**Gathering takes one pass.** Keep `odd_end`, the place where the next odd value goes. Read the values from left to right. Leave an even value where it is. Swap an odd one with the value at `odd_end`, then move `odd_end` on by one.

Watch the orange group grow in the picture below. Watch the order of the blue values too.

<figure data-figure="gather"></figure>

The even values were 4, 2, 6 and are now 4, 6, 2. The swaps don't keep any order, and they don't have to, because each half is sorted next.

<figure data-figure="sort-halves"></figure>

### Why it's correct

During the pass, every place before `odd_end` holds an odd value. Every place from `odd_end` up to the one being read holds an even value. A swap keeps both true: the odd value joins the front group, and the even one only moves to the end of its own group. So when the pass ends, `odd_end` is exactly where the even half starts.

If the list starts with odd values, `i` and `odd_end` are the same place. The value swaps with itself, and nothing goes wrong.

Each sort then stays on its own side of `odd_end`. The groups stay apart, and each ends up in its own order.

### Why not sort first?

It is tempting to sort the whole list once, gather the odd values, and then reverse the odd half. The picture below tries that on the first example.

<figure data-figure="sorted-too-early"></figure>

It leaves `[9, 7, 1, 6, 2, 4]`. The swaps break the order that the sort had just made. So gather first and sort last.

### Cost

The gathering pass takes O(n) time. The two sorts take O(n log n) together, so the total is O(n log n).

Gathering needs O(1) extra space, because it only swaps inside the list. The rest depends on how each language sorts. The C++ code sorts each half inside the list. The Python and JavaScript code copies the halves out and back, which takes O(n) space. Java sorts a plain `int` array only from smallest to largest, so its code reverses the odd half afterwards.
