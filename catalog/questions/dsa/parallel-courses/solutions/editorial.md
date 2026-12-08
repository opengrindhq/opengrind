## Rescan every semester

For each semester, go through the courses not yet taken. A course is ready when every relation that ends at it has its first course already finished. Take all the ready courses together, and repeat. If a semester finds no ready course while some courses remain, they can never start, so the answer is -1.

This is correct, because the rule is checked directly each time. But each semester looks at every course and every relation, and there can be as many semesters as courses. On a line of ten thousand courses that is far too much work.

## Count the layers of a topological sort

Count, for each course, how many prerequisites are still unfinished. Those courses with a count of zero form the first semester. Taking them lowers the count of every course that depends on them. Any course whose count reaches zero is ready for the next semester.

Each round of this process is one semester: the courses ready at its start are all taken together, and the courses they unlock wait for the round after. So the number of rounds is the answer. If some course is never taken, the courses wait on each other, and the answer is -1.

On the first example, `n = 4` with relations `[1,2]`, `[2,3]`, `[1,4]`: courses 1 is the only course with a count of zero, so semester 1 takes course 1. That unlocks courses 2 and 4, which are both ready for semester 2. Taking them unlocks course 3, which is taken in semester 3. Three semesters, and every course was taken.

Each course and each relation is looked at once, so the time is O(n + relations) and the space is O(n + relations).
