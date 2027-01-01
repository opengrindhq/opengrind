## Keep one list and insert at the split

The rule is short, but it changes its mind. Each number you place becomes the last element of its list. That changes the next comparison.

You must return one list, so a first idea is to build that list directly. Keep the numbers of `first` at the front and the numbers of `second` behind them. Remember the split, the place where `second` begins.

Both last elements are easy to find. The last of `first` sits just before the split. The last of `second` is the last of the whole list.

The picture below runs this on the first example. Watch what has to move when 8 joins `first`.

<figure data-figure="one-list"></figure>

A number for `second` goes on the end, and nothing moves. A number for `first` lands in the middle, so all of `second` slides one place right.

This is correct, and 50 numbers are few enough for it. But with `n` numbers, one insert can move almost `n` of them. Many inserts behind a long `second` take O(n²) time. The list itself takes O(n) space.

The sliding does no useful work. It happens only because `first` has no room to grow.

## Place each number by the two last elements

Both lists only ever grow at the end. So give each one its own list, and no number has to move to make room for another.

Start `first` with `nums[0]` and `second` with `nums[1]`. For each later number, read the two last elements and add the number behind the larger one. When every number is placed, join the lists once. Following the rules step by step like this is called simulation.

The picture below runs it on the same example. Each step marks the two ends it compared and the number it added. Watch how the new number becomes an end for the next step.

<figure data-figure="two-lists"></figure>

The new number takes no part in its own comparison. The 2 joins `second` because 4 is not larger than 6. The 2 matters only at the next step, when it is the end of `second`. Then 4 is larger than 2, so 8 goes to `first`.

### Why it is correct

The code places the numbers in the order the rule asks for. At each step, the last elements of its lists are the ones the rule compares. So every number goes where the rule sends it. Joining `first` before `second` gives the order to return.

### The trap: the ends change

It is tempting to compare `nums[0]` with `nums[1]` once and keep that result. That is right for the third number only. The picture below runs this mistake on `nums = [50, 40, 30, 20, 10]`.

<figure data-figure="opening-trap"></figure>

After 30 joins `first`, its last element is 30, not 50. Now 30 is smaller than 40, so 20 belongs in `second`. Read both ends again before every placement.

### Cost

Each number is placed once, with one comparison and one add at the end. Joining the lists copies each number once more. That is O(n) time. The two lists hold all `n` numbers between them, so the space is O(n).
