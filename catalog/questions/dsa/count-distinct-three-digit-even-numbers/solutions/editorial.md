## Write every order of three entries

Writing the numbers is easy. Counting each one once is the hard part, because equal digits in the list write the same number more than once.

Start with the most direct way. Choose an entry for the first digit, another for the middle and another for the last, in every possible way. Three checks decide what to keep:

- The three entries sit at different positions, so none is used twice.
- The first digit isn't 0 and the last digit is even. An even last digit is all it takes to make a number even.
- The number hasn't been kept before. A set, which holds each value only once, takes care of that.

The picture below runs this on `digits = [4, 4, 1]`. Watch the two 4s: when they swap places, the order is new but the number isn't.

<figure data-figure="every-order"></figure>

Six orders wrote only two different numbers. Without the set, the answer here would be 4.

There are `n × (n - 1) × (n - 2)` orders, so this takes O(n³) time. For ten entries that is 720 orders, which is quick. The set holds at most 450 numbers, however long the list is. Python's `permutations` also keeps a copy of the `n` positions, so the space is O(n). The plain loops in the other languages need no such copy.

## Check every candidate number

Turn the question around. Instead of asking what the list can write, take each possible answer and ask whether the list can write it.

There are few possible answers. Even three-digit numbers run from 100 to 998 in steps of 2, and there are only 450 of them. This range also settles two rules at once: no candidate starts with 0, and every one is even.

One test is left. A number can be written exactly when the list has enough copies of each digit it needs. So count the copies in the list once. Then count what each candidate needs, and compare digit by digit.

The picture below does this for the same list. Compare each new row with the top one: a candidate fails as soon as one box needs more than the list has.

<figure data-figure="copies"></figure>

### Why it's correct

Every number we could count is a candidate, so none is missed. Each candidate is checked once, so none is counted twice, and no set is needed.

The comparison must use copies. If you only ask whether each digit appears somewhere in the list, 444 passes for `[4, 4, 1]`. On `digits = [2, 4, 6]`, that mistake counts 27 numbers, such as 222. The answer is 6.

### Cost

Counting the copies reads the list once, so it is O(n) time. The 450 candidates take the same work for any list. Both rows of counts have ten boxes, so the space is O(1).
