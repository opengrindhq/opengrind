## Pattern

Store the prefixes of one list in a set, then look up the prefixes of each number in the other list, longest first.

## Key insight

Whatever a pair shares is a prefix of its arr1 number. So the prefixes of arr1 can be stored once, and one lookup asks about the whole of arr1. Each arr2 number then needs at most nine lookups, one for each length.

## Questions that lead there

1. Show `question`. How would you find the answer with no cleverness at all?
2. Show `every-pair`, then step through it. How many boxes does one comparison fill?
3. How many pairs are there when each list has 50,000 numbers?
4. Take the pair 345 and 3456. What they share is a prefix of 3456. Which other number is it a prefix of?
5. What could you write down from arr1 before looking at arr2?
6. Show `store`, then step through it. How do you get from 345 to its next prefix?
7. For 1299, which prefix would you look up first? Why that one?
8. Show `lookup`, then step through it. When 1299 is not in the set, what do you know about every arr1 number?
9. After finding 12, why is there no need to look up 1?
10. The best is now 2. Which prefixes of 3456 are still worth a lookup?
11. How many digits can a number have here? What does that say about the cost of one number?

## Traps

- **Leaving out single digits.** Ask: "Can a shared prefix be one digit long? What do 7 and 71 share?" Let them run `lone-digit-prefix`.
- **Looking up only whole numbers.** Ask: "What if the arr2 number is longer than the arr1 number?" Let them run `whole-match-trap`.
- **Stopping at the first pair that shares a digit.** Ask: "Is the first pair you find always the best one?" Let them run `first-pair-trap`.
- **Going from shortest to longest and stopping at the first find.** Ask: "If you find 1 first, what do you know about 12?" Let them run `example-1`.

## Prerequisites

- Hash sets, and what a lookup costs.
- Dropping the last digit of a number by dividing by ten.
