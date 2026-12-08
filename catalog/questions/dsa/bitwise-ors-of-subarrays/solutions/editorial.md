## Extend every run from every start

Pick a starting position. Extend the run one element at a time, keeping a running OR. Each time the run grows, add its OR to a set. Do this from every starting position, and the size of the set is the answer.

This is correct, because every run is visited. It is also slow. With 50,000 elements there are about 1,250,000,000 runs, so the time is O(n^2), and that is far too much work in most languages.

## Keep the distinct ORs of the runs ending here

Walk through the list from left to right. At each position, keep the set of distinct ORs of the runs that end at that position.

When the next element x arrives, every run that ended at the previous position can be extended by x, giving its OR with x. A run that starts at x is new. So the new set is x on its own, plus (y OR x) for each y in the old set. Add that set to the overall answer set, and move on.

Why is the set small? Adding elements to a run only turns bits on, never off. So as the runs ending here get longer, their ORs grow, and each change adds at least one bit. A number up to 10^9 has at most 30 bits, so the set holds at most 31 values.

Take the third example, `[0, 7, 0]`. After the first 0, the set is {0}, and the overall set is {0}. After the 7, the runs ending here are [7] and [0, 7], both giving 7, so the set is {7}, and the overall set is {0, 7}. After the last 0, the runs ending here are [0], [7, 0] and [0, 7, 0], giving 0, 7 and 7, so the set is {0, 7}. The overall set stays {0, 7}, and the answer is 2.

Time is O(n · log V), where V is the largest value. Space is O(n · log V) for the overall set.
