## Pattern

Sort two lists and pair them in order, then use prefix and suffix sums to try every choice of the one odd entry.

## Key insight

The copied entry walks with its copy for as long as it can, so it costs one spread: the highest of three values minus the lowest. Once you choose which entry that is, pairing both lists in order settles the rest. The gaps on its two sides are running sums you can look up.

## Questions that lead there

1. Show `question`. How many times must you copy, and how do you know?
2. An entry at 2 is the one you copy, and it must become 6 and 8. When would you make the copy? Show `shared-walk`, one stage at a time.
3. What if the entry lies between its two values? What does it cost then?
4. Show `untangle` at its first stage. Two walks cross. What could the two entries do where they meet? Step through the other two stages.
5. So with no crossings left, which values does the lowest entry take? Which two does the copied entry take?
6. How would you find the best entry to copy? Show `each-source`, then step through it.
7. How many gaps is that for 100,000 entries?
8. Look at two neighbouring rows. Which gaps did you add up again?
9. An entry comes before the copied one. Which value does it pair with? And if it comes after? Show `running-sums`, then step through it.
10. What is still missing from each row? Show `look-up`, then step through it.
11. The lowest total is 5. Why is the answer 6?

## Traps

- **Always copying the largest entry.** Ask: "Is there an entry already standing next to the spare value?" Let them run `copy-largest-trap`.
- **Charging the copied entry two separate gaps.** Ask: "Which stretch do the entry and its copy walk together?" Let them run `falling-small`.
- **Charging only the distance between the two values.** Ask: "What if the entry starts outside them?" Let them run `example-4`.
- **Forgetting the push after the copied entry.** Ask: "Once the copy takes a value, which value is left for the next entry?" Let them run `unsorted-small`.
- **Forgetting the copy's own step.** Let them run `zeros-only`.
- **A total kept in 32 bits.** In C++ or Java, let them run `random-big`.

## Prerequisites

- Sorting a list, and the gap between two numbers as an absolute difference.
- A running total over a list.
