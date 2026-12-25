## Check the one order that can work

The numbers may be put in any order, but the question doesn't say which order to try.

The slow way is to try every order. Four numbers have only 24 orders, but 20 numbers already have more than two million million million. With up to 1000 numbers, that can never finish.

Checking only the order given is quick, but it can be wrong. The picture below works out its gaps on the first example. A gap is the next number minus the one before it.

<figure data-figure="as-given"></figure>

The answer false is wrong there, because `1, 4, 7, 10` is a progression made of the same numbers.

### Why one order is enough

Most orders are hopeless, and for the same reason. The picture below shows it with three orders of the example.

<figure data-figure="one-order"></figure>

Equal gaps all have the same sign. So unless every number is equal, a working order must climb all the way or fall all the way. The falling order is the climbing one read backwards, so the two pass or fail together. That leaves one order to check: smallest number first.

If every number is equal, all the gaps are zero, and there is only one way to write the list.

### The check

Sorting gives us that order. Take the gap between the first two numbers. Then walk along the neighbours and compare each gap with it.

<figure data-figure="every-gap"></figure>

If a gap differs, return false at once. If the walk reaches the end, return true.

### Why every gap must be checked

A tempting shortcut looks only at the two ends. If the first gap is 2 and there are three gaps, the ends should be 6 apart. The next picture shows a list, `[6, 0, 3, 2]`, that passes this test and still fails.

<figure data-figure="one-gap-off"></figure>

The ends say nothing about the numbers between them. The walk can't be fooled this way, because it compares every pair of neighbours. When it finds a different gap, no other order can save the list.

Three small cases need no extra code:

- **Two numbers** have one gap, so the answer is always true.
- **All numbers equal**, such as `[3, 3, 3, 3]`, have gaps of 0, so the answer is true.
- **Some numbers equal**, such as `[1, 1, 2, 2]`, have gaps 0, 1 and 0, so the answer is false.

In JavaScript, pass `sort` a comparator. Without one it compares numbers as text and puts 10 before 4, so the first example wrongly gives false.

### Cost

Sorting takes O(n log n) time. The walk takes O(n), so the sort decides the total: O(n log n). The sorted copy takes O(n) space.
