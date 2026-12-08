## Try every subset

With at most 16 numbers there are at most 2¹⁶ − 1 = 65,535 non-empty subsets. For each one, OR its values together, keep the largest OR seen so far, and count the subsets that reach it. Each subset costs up to 16 steps, so the total is O(n · 2ⁿ), about a million steps here. At these limits that is fast, so the brute force is a fine answer. It stops being fine if the list gets much longer.

## Count subsets by their OR value

Build the answer one number at a time. Keep a count for each OR value that some subset so far has reached. When a new number arrives, every existing subset can either skip it or take it, so each count moves to the OR with that number. The new number also starts a subset of its own.

Two facts keep this short. Adding a number never lowers an OR, so the largest OR is the OR of all the numbers, and the answer is the count stored under the largest key. The number of distinct OR values is at most 2¹⁷, since every value is below 10⁵, so the table stays small.

Time is O(n · D) where D is the number of distinct OR values. Space is O(D).

Walkthrough on the first example, `nums = [6, 1, 1]`.

- Add 6: the table is {6: 1}.
- Add the first 1: 6 can take it and reach 7, and the 1 starts its own subset. The table is {6: 1, 7: 1, 1: 1}.
- Add the second 1: 6 takes it and reaches 7, 7 takes it and stays at 7, and 1 takes it and stays at 1. The new 1 also starts its own subset. The count for 7 is now 3.

The largest key is 7, so the answer is 3.
