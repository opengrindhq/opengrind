## Count each kind, then walk the sandwiches

Only the number of students who want each kind matters for the first sandwiches. Count the students who want 0 and the students who want 1.

Then walk the sandwiches from the top. For each sandwich, if at least one student still in line wants that kind, that student takes it, so decrease that kind's count. If nobody left wants the sandwich on top, the process stops there. The students still in line are exactly the ones who could not eat, so the answer is the number of sandwiches not yet taken, which is the number of students still in line.

Walk through the second example, `students = [1, 0, 1]` and `sandwiches = [0, 1, 0]`:

- Counts: one student wants 0 and two want 1.
- Top sandwich 0: one student wants 0, so it is taken. Count of 0s is now 0.
- Next sandwich 1: two students want 1, so one is taken. Count of 1s is now 1.
- Next sandwich 0: nobody left wants 0, so the process stops. Two students have eaten, and 3 - 2 = 1 is left.

The answer is `1`.

Counting takes one pass over the students, and the walk takes one pass over the sandwiches. That is O(n) time. The table has only two entries, so the extra space is O(1).
