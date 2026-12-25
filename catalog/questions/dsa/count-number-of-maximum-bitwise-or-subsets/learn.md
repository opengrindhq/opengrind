## Pattern

Adding numbers one at a time, and keeping a count for each OR instead of the subsets themselves.

## Key insight

Taking one more number never lowers an OR, so the largest OR is the OR of all the numbers. Two subsets with the same OR change in the same way from then on, so one count can stand for all of them.

## Questions that lead there

1. Show `question`. What is the OR of the 6 and the first 1? Which places have a 1?
2. How many non-empty subsets does a list of 3 numbers have? And a list of 16?
3. Show `every-subset`, then step through it. At step 3, why does the count start again?
4. At step 5 the OR is 7 again. Why is this a different subset from step 3's?
5. Can taking one more number ever lower an OR? So which subset is sure to reach the largest one?
6. Two subsets have the same OR, and both take the next number. What can you say about their new ORs?
7. So what do you need to remember about the earlier subsets?
8. When a new number arrives, what can each earlier subset do? Which new subset has no earlier one in it?
9. Show `one-by-one`, then step through it. Before each step, ask for the count under OR 3.
10. A number adds no new bit to a subset. Does taking it still make a different subset? Show `skip-no-new-bit`, then step through it.
11. How many different ORs can there be, if every number is at most 100,000?

## Traps

- **Refusing a number that adds no new bit.** Ask: "If a number changes nothing in the OR, is the subset with it the same subset?" Let them run `redundant-middle-trap`: this gives 2, and the answer is 3.
- **Treating equal values as one.** Ask whether two 5s at different positions give one subset or three. Let them run `two-equal`.
- **Answering 1, for the full list only.** Ask which numbers can be left out without losing a bit. Let them run `all-ones`: any of the 255 subsets will do.
- **Changing the counts while reading them.** Ask: "Could this 1 be taken twice by the same subset?" Let them run `example-1`: with the keys copied but the counts read live, it gives 4, and the answer is 3. In Python, looping over the map itself stops with an error.

## Prerequisites

- Bitwise OR, and how a number looks in binary.
- Why a list of n numbers has 2ⁿ − 1 non-empty subsets.
- Counting with a hash map.
