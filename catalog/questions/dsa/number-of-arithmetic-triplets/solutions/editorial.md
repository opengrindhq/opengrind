## Check every pair, then scan for the third

A triplet is three numbers that climb by `diff` each time. They don't have to stand next to each other, so there are many groups to consider.

The simplest way is to try every pair as the first and middle numbers. If their gap isn't `diff`, no third number can help, so move on. If it is, scan the later numbers for one that is `diff` above the middle.

The picture below walks the first example, `nums = [1, 3, 5, 8, 10]` with `diff = 2`. Watch how few pairs are worth a scan.

<figure data-figure="every-pair"></figure>

It is correct, because it tries every pair in order and scans everything after a good one.

A list of `n` numbers has about n²/2 pairs. No number repeats, so each first number has at most one middle number, and so at most one scan. Together the scans add at most about n²/2 more checks. That makes O(n²) time, and O(1) space. Here `n` is at most 200, about 20,000 pairs and at most as many scan checks, so this version is fast enough. It gets slow only when the list is much longer.

## Ask for the two numbers each first number needs

Look at the pair 3 and 5 again. The third number had to be 7, and nothing else. We knew that before the scan began.

In fact, the first number settles everything. If it is `x`, the middle must be `x + diff` and the third must be `x + 2 * diff`. So don't search for them. Ask whether they are in the list.

To answer that quickly, first put every number in a hash set. That is a collection that can say whether it holds a value without reading through its items. Then take each number as `x` and ask for its two places.

The picture below runs this on the same list. Watch where the braces end: on a blue place, or on a white one.

<figure data-figure="two-places"></figure>

### Why nothing is missed

Every triplet has one first number, and each number gets one turn as the first. The list has no repeats, so two numbers can't both be the middle, or both be the third. Each turn therefore finds one triplet or none, and no triplet is counted twice.

The order `i < j < k` needs no check. The list is increasing, so a larger number always stands further right.

### Two shortcuts that fail

It is tempting to ask only for `x + 2 * diff`. If both ends are there, surely the middle is too? The picture below tries that on `nums = [2, 5, 6]` with `diff = 2`. It counts 2 and 6, though there is no 4.

<figure data-figure="ends-only"></figure>

The other shortcut checks only three neighbours at a time. The next picture runs it on `nums = [1, 2, 4, 5, 7, 8, 10]` with `diff = 3`. It returns 0, but the answer is 3.

<figure data-figure="neighbours-only"></figure>

### Cost

Filling the set takes one pass, and asking takes another. Each question takes constant time on average, so this is O(n) time. The set holds every number, so it is O(n) space. On 200 numbers you won't notice the difference. On a million numbers, there are about 500 billion pairs to check, and this takes at most two million questions.
