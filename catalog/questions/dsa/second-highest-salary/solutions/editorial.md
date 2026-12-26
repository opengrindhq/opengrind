## One pass over the employees

Finding the highest salary is easy. The second-highest is harder, because several employees can share the top salary, and none of them is second.

### Start with a sort

Put the employees in order, highest salary first. It is tempting to skip one employee and take the next. The picture below tries that on five employees, three of them tied at the top.

<figure data-figure="skip-one"></figure>

Skipping one employee gives Lee, who earns the top salary too. The fix is to pass everyone at the top. The first employee left is the answer, if the sort keeps tied employees in input order.

That works, but sorting takes O(n log n) time, and the sorted copy takes O(n) space. It puts every salary in order, and we need only one of them.

### Keep only two places

Once two different higher salaries have been read, an employee can never be second. So two places are enough:

- **Top place:** the highest salary read so far.
- **Second place:** the highest salary below the top one.

Each place holds a salary and the first name that earned it. Read the list once. Each employee does one of three things:

- **Earns more than the top salary.** Whoever is in top place moves down to second place. The new employee takes top place.
- **Earns less than the top salary, but more than second place.** The new employee takes second place.
- **Anything else.** Nothing changes.

Watch the orange line in the picture below. It marks the salary in second place, and it only ever rises.

<figure data-figure="hold-two"></figure>

Cy is the answer, though Dee came later with a higher salary. Dee only tied the top.

Now the list that broke the skip. Watch second place while Lee and Mo are read.

<figure data-figure="ties-at-the-top"></figure>

### Why nothing is missed

After each employee, the two places are right for everyone read so far. A new top salary keeps this true, because the old one was the highest until then. A lower salary keeps it true, because it takes second place only when it is higher than the one there. So after the last employee, second place is right for the whole list.

### The traps

**A tie for second place.** The first name in the input wins, so a tie must not replace it. Take Pat 700, Quin 300, Rae 700 and Sam 300. The answer is Quin. Code that lets a tie take second place returns Sam.

**No second place.** If everyone earns the same, or there is only one employee, second place is never filled. The answer is an empty string.

**A salary of zero.** Zero is a real salary, so it can't also mean "empty". The code starts both places at -1, which no salary can equal.

### Cost

Each employee is compared with at most two held salaries. That makes O(n) time for the whole list. The two places take O(1) space, however long the list is.

Two passes would also take O(n): find the top salary, then the highest one below it. One pass reads the list only once, so it still works when employees arrive one at a time.
