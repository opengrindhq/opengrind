## Check the leap rules

Everyone remembers that a leap year comes every four years. The hard part is the years that end in 00, because most of them are not leap years.

The simplest idea is to count the days of each year, one by one, and see if you reach 366. That takes about 365 steps a year. It also can't start until you know how long February is, and that is the question itself. So counting only adds work, and it still needs the rule.

### Where the rule comes from

A year is a little shorter than 365 and a quarter days. An extra day every fourth year is almost right, but it adds slightly too many. So the calendar makes two corrections:

- Every multiple of 4 is a leap year.
- A century year, one that ends in 00, is not.
- But a century year that is a multiple of 400 still is.

The picture below adds these rules one at a time. Watch 1900 and 2000: each rule before the last gets one of them wrong.

<figure data-figure="layers"></figure>

### Ask the strongest rule first

The insight is that a later rule always beats an earlier one. So the code asks about 400 first. A yes there settles the year at once. If it says no, the year is a leap year only when it is a multiple of 4 and not of 100.

To test for a multiple, look at the remainder, written `%`. It is 0 exactly when the year is a multiple.

The picture below runs these checks on the first example. Watch how far down each year goes before it is settled.

<figure data-figure="checks"></figure>

This is correct because every year falls into one of four groups, and the picture shows one of each. It is a multiple of 400, another century year, another multiple of 4, or none of these. Each group gets the answer the calendar gives it. Each year is also judged alone, so repeated years and the order of the list change nothing.

### The traps

**Stopping at 4.** With only the first rule, 1900 comes out as `Yes`. The test `century-trap` catches it.

**Forgetting 400.** With only the first two rules, every century year is `No`, so 2000 is wrong. The test `leap-400-trap` catches it.

**Moving the brackets.** The check for 100 belongs with the check for 4. If it covers the check for 400 as well, 2000 is a multiple of 100 and comes out as `No`. The same test, `leap-400-trap`, catches that.

### Cost

Each year needs at most three remainders, so n years take O(n) time. No method can beat that, since every year needs its own answer. Apart from the list we return, the space is O(1).
