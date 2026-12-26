## Count the employees who meet the target

The code is short, so the care goes into two small choices. Does an employee who worked exactly the target count? And may we stop before the end of the list?

Start with the plainest method: look at every employee and compare their hours with the target. That is one comparison each, so 50 employees take 50 comparisons. Nothing here is slow, so there is no waste to remove. This plain method is also the best one.

It works because each employee can be judged alone. Whether employee 3 met the target depends on their own hours and nobody else's. So we never compare two employees, and we never need to sort the list.

1. Start the count at 0.
2. For each employee, check whether their hours are at least the target.
3. If they are, add one to the count.
4. After the last employee, return the count.

The picture below runs this on the first example, with a target of 7. Watch the two employees who worked exactly 7 hours, and what happens after the one who worked 3.

<figure data-figure="check-each"></figure>

### Why it's correct

Every employee is checked once, so nobody is missed and nobody is counted twice. The count goes up only for someone who met the target. After the last check, it is the number of employees who did.

"At least" includes the target itself, so the comparison is `h >= target`. With `h > target`, one employee who worked 5 hours with a target of 5 gives 0. The right answer is 1. The test `single-meets` catches this.

### Why we can't stop early

It is tempting to stop at the first employee who falls short. The picture below runs that wrong idea on the same employees.

<figure data-figure="stop-early"></figure>

The list is in no particular order. One employee who falls short tells us nothing about the ones after them. The test `rising` shows it at its worst: the hours go from 1 to 8 and the target is 4. The first employee falls short, so this version returns 0, and the right answer is 5.

### Cost

For `n` employees we make `n` comparisons, which is O(n) time. In an unsorted list, any employee we skip could change the answer, so we can't do better. We keep only the count and the current employee's hours, so the extra space is O(1).
