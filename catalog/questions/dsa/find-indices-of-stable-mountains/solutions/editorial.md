## Mark the tall mountains first

The rule is short, but it is easy to check the wrong mountain. A mountain's own height does not make it stable. The height that matters belongs to the mountain in front.

A careful way is to split the work in two. First walk the row and mark each mountain: is it taller than `threshold`? Then walk it again from mountain 1. Each mountain reads the mark of the one in front of it, and is stable if that mark is a yes.

The picture below runs the second walk on the first example. Watch the arrow. It always goes from a mark to the number one place further on.

<figure data-figure="mark-first"></figure>

This is correct, because every mountain with one in front of it gets one look at the right mark. The two walks take O(n) time.

The list of marks takes O(n) space. Yet each mark is read at most once, and the last one is never read. So we can do without the list.

## Look back once from each mountain

Whether mountain `i` is stable depends on one number: `height[i - 1]`. That number is already in the input. So we can compare it with `threshold` at the moment we reach mountain `i`, and store no marks.

Start at mountain 1, since mountain 0 has nothing in front of it. At each mountain, look one place back. If that height is greater than `threshold`, add `i` to the answer.

The picture below runs this on the same example. The orange column is the one compared with the line. The grey one, behind it, is the one being settled.

<figure data-figure="look-back"></figure>

Mountain 1 is 8 high, well above the threshold of 5, and still isn't stable. Mountain 3 is only 2 high, and is stable. This type of walk is called a linear scan: one pass, with a small check at each item.

### Why nothing is missed

Every mountain from 1 to the end is visited once. Each check is the rule from the question, word for word. No check depends on an earlier one, so there is nothing else to remember.

Three slips break it:

- **Checking `height[i]`.** On `height = [9, 1]` with `threshold = 8`, mountain 1 is stable because mountain 0 is 9 high. Its own height, 1, says no.
- **Adding the tall mountain's number.** On the same input that returns 0, but the answer is 1.
- **Using `>=`.** On `height = [4, 9, 4, 4]` with `threshold = 4`, only mountain 2 is stable. A height of exactly 4 is not taller than 4, but `>=` also lets in mountains 1 and 3.

### Cost

There are `n - 1` mountains to settle, and each takes one comparison, so this is O(n) time. Apart from the answer, we store only a position or two. That is O(1) extra space. The answer itself can hold up to `n - 1` numbers.
