## Fill a table over sets of finished courses

When more courses are open than fit in a semester, some must wait. The wrong choice can cost a whole semester, and you only find out later. A course is open when everything it needs is already finished.

A quick rule is to take the open courses that unlock the most others. The picture below runs it on five courses, two a semester. The bottom row is a better plan. Watch what happens to course 4.

<figure data-figure="most-unlocks"></figure>

The rule needs four semesters where three are enough. Rules that look further ahead, such as the longest chain first, fail on other cases. So we can't pick by a rule. We have to try the choices.

Trying every plan is far too slow. With 15 courses taken one at a time, there are 15! orders, over a trillion. Two facts cut this down.

### A semester should be full

Suppose a plan leaves a place empty while some open course waits for a later semester. The picture below moves that course forward into the empty place.

<figure data-figure="fill-the-gap"></figure>

The move is always allowed. The course was already open, and finishing it earlier can't block anything after it. The plan never gets longer, and here it gets shorter. So we only try full semesters. When fewer courses are open than the limit, we take them all.

### Only the finished set matters

Two plans may finish the same courses in a different order. From then on, both have the same courses left and the same ones open. So the slower plan can never win, and we keep one number: the fewest semesters that reach that set.

The picture below uses the same five courses. Each column is a set of finished courses, and each step fills one semester. Watch the columns that are reached twice.

<figure data-figure="finished-sets"></figure>

The answer is the count of the last column, where every course is finished.

### One number for each set

Give each course one bit of a number: 1 for course 1, 2 for course 2, 4 for course 3, then 8 and 16. A set of courses is the sum of its bits, so courses 1 and 3 make 5. The counts then fit in a list indexed by that number.

Such a number is called a bitmask. Filling a list with the best answer for each one is bitmask dynamic programming. The bits also make "is it open?" one check: `need[c] & done == need[c]` says that everything course `c` needs is in the finished set.

### Why nothing is missed

A semester only adds courses, so it always leads to a larger number. Go through the numbers in increasing order, and every way into a set has been counted before we start from it. So its count is final.

By the first fact, some fastest plan fills every semester as far as it can. The table tries every full semester from every set it reaches, so it tries that plan too.

A semester's courses must be open before it begins. If a course could join its own prerequisite in the same semester, seven courses in a chain, two a semester, would take 4 semesters instead of 7.

### Cost

There are `2^n` sets, 32,768 for 15 courses. From each one we try groups of the courses not in it. Each course is then finished, taken now, or left for later. That is three choices a course, so the time is at most O(3^n), about 14 million for 15 courses. The list of counts takes O(2^n) space.
