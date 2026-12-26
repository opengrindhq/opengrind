## Pattern

Measure both things from one fixed start, then subtract. Whatever lies before the nearer one cancels out.

## Key insight

Give each date a day number: the days in the full years before it, in the full months before it in its own year, and the day itself. Both numbers count from the same fixed start, so their difference is the gap. Leap days are the only hard part.

## Questions that lead there

1. Show `question`. How would you find the gap with a wall calendar and a finger?
2. Show `walk` and step through it. Before the second step, ask what comes after 28 February 2000.
3. How many steps would that take from the first day of 1971 to the last day of 2100? Which of those steps feel wasted?
4. If you knew how far each date is from one fixed start, what would you do with the two numbers? Show `line` and step through it.
5. Which years and months are over by 27 February 2000? Show `add-up`. Before each step, ask which number goes into the next box.
6. How many leap days are there in the years before 2000? Show `full-years` and let them say each division first.
7. Is 2100 a leap year? Show `century` and step through it.
8. What does your subtraction give when the first date is the later one? Show `wrong-order`.

## Traps

- **Making every fourth year a leap year.** Ask how many days February 2100 has. Let them run `century-trap`: the rule gives 2, not 1.
- **Trusting the order of the dates.** Ask what happens when the later date comes first. Let them run `reversed-order`: it gives -130, not 130.
- **Counting the date's own month as a full month.** Ask whether February is over on 28 February. Let them run `leap-2000`: it gives 4, not 2.

## Prerequisites

- The lengths of the months, and which years are leap years.
- Division that rounds down, and remainders.
- Splitting a text into numbers.
