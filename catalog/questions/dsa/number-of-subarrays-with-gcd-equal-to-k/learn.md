## Pattern

Counting runs by where they end. A small map of results, each with a count, is carried from one end position to the next. It works for the GCD because a longer run can only lose factors.

## Key insight

Each time a run's GCD changes, it falls to half or less. So the runs that end at one number have at most 30 different GCDs for values up to a billion. Keep each GCD with how many runs have it. The next number's map comes from this one, plus the number alone.

## Questions that lead there

1. Show `question`. Why does the run with only the 18 not count, when 18 is a multiple of 6?
2. How would you count the runs with no cleverness at all? Show `every-run`, then step through it.
3. When the run grows by one number, do you have to look at its older numbers again?
4. How many runs does an array of 1,000 numbers have? How many different GCDs are in each column of our small grid?
5. Take only the runs that end at the last number. Show `lost-factors` up to the runs. Make a run longer: can a factor it lost come back?
6. Now show the factors that go. How much smaller must the GCD get each time it changes? So how many different GCDs can one end position have?
7. A new number arrives. Which runs end at it? How does each one relate to a run that ended just before?
8. Two of those runs have the same GCD. Can they ever differ later? What do you need to remember about them?
9. What do you add to the total at each number? Show `carry-counts`, then step through it.

## Traps

- **Counting runs of multiples of k.** Ask: "Every number divides by k. Could something bigger divide them all too?" Let them run `edge-trap-multiples`.
- **Leaving out the number alone, or adding it after the count is read.** Ask: "Which runs have only one number, and where do they get counted?" Let them run `edge-single-match`.
- **Updating the old map instead of building a new one.** Runs that ended one place earlier stay in the map, though they don't end here. Let them run `edge-all-nines`.
- **Stopping the walk as soon as the GCD equals k.** Ask: "Could one more number leave the GCD the same?" Let them run `example-4`.
- **Keeping each GCD without its count.** Two runs can share one GCD, and both must be counted. Let them run `example-2`.

## Prerequisites

- The greatest common divisor, and how to work it out for two numbers.
- Splitting a small number into prime factors.
- Hash maps that hold a count for each key.
- Nested loops over the starts and ends of runs.
