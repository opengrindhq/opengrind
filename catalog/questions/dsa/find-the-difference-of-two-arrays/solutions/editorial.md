## Scan the other list for each value

A value belongs in an answer when the other list doesn't hold it. But looking at a value in one list tells us nothing about the other list.

The simplest way is to go and look. Take each value of `nums1` and compare it with `nums2` from the left. If a match turns up, the value is in both lists, so leave it out. If nothing matches, add it to the first answer, unless an earlier copy is already there.

That gives only the first answer. The second one asks the opposite question, so do the same for each value of `nums2` against `nums1`.

The picture below walks the fourth example, `nums1 = [1, 3, 1, 6]` and `nums2 = [3, 5, 3, 7]`. The grid has a row for each value of `nums1` and a column for each value of `nums2`. The first four steps work along the rows, and the next four work down the columns.

<figure data-figure="scan-each"></figure>

This is correct, because no value is added until the whole other list has been compared with it. But that is also the cost. It took four comparisons to learn that 6 isn't in `nums2`. The second 1 took four more and changed nothing.

Say the lists have `n` and `m` numbers. In the worst case, every value is compared with the whole other list, in both directions. That is O(n × m) time, up to two million comparisons here. The answers take O(n + m) space.

## Build a hash set from each list

Each scan asks the same kind of question: does that list hold this value? A set answers it in about one step, however many values it holds. It also keeps only one copy of each value.

So put each list in its own set, then:

1. For each value in the first set, ask the second set. If it says no, add the value to the first answer.
2. For each value in the second set, ask the first set. If it says no, add the value to the second answer.

The picture below runs this on the same lists. The repeats are gone before the first step, so the grid is smaller. Watch the 1: a single "no" crosses out its whole row. The scan needed 25 comparisons for these lists. Here it takes six lookups.

<figure data-figure="lookup"></figure>

A set that finds a value directly like this is called a hash set. Keeping the values of one set that another lacks is called the set difference.

### Why it's correct

A set holds exactly the values of its list. So when the other set says no, the value is nowhere in the other list. Every different value of each list is asked about, so none is missed. Each comes up once, so no answer has a repeat.

Two slips are common. One is to go through the list instead of its set, with no check for repeats. On `nums1 = [7, 7, 7, 9]` and `nums2 = [9, 9]`, that returns three 7s where the answer has one.

The other is to compare how often a value appears. On `nums1 = [2, 6]` and `nums2 = [6, 6, 9]`, the 6 appears more often in `nums2`. It still belongs in neither answer, because both lists hold it.

### Cost

Building the sets takes one step per number, and each different value gets one lookup. Adding and looking up take constant time on average, so this is O(n + m) time. The sets hold at most every number of both lists, so it is O(n + m) space.
