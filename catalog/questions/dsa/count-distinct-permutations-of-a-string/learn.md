## Pattern

Count every ordering as if all the letters differed, then divide out the ones that look the same.

## Key insight

The k copies of a letter can trade places in k! ways without changing the string. So every string is counted k! times, and dividing by k! puts that right.

## Questions that lead there

1. Show `question`. If the two a's could be told apart, how many orderings would there be?
2. How would you find the answer with no cleverness at all? Show `every-ordering`, then step through it.
3. Look at the lines that share a colour. What is different between them, and what is the same?
4. Every string came up twice. Why twice, and why every one of them?
5. How many orderings would that be for 15 different letters?
6. Now say a letter appears three times. In how many ways can its copies trade places?
7. So how do you get from the number of orderings to the number of strings? Show `take-out-repeats`, then step through it.
8. What happens to the count when a letter appears only once?
9. Why can one letter be handled without thinking about the others?

## Traps

- **Dividing by the count instead of its factorial.** Two copies hide the mistake, because both are 2. Ask how many orders three copies have. Let them run `triple-letter-trap`.
- **Dividing for one repeated letter only.** Ask what the other repeated letter does to the count. Let them run `two-pairs`.
- **Counting only copies that sit side by side.** The copies can be anywhere in the string. Let them run `unsorted-pairs`.
- **Keeping the result in a 32-bit integer.** The count before dividing is already too big. In C++ or Java, let them run `fifteen-distinct`.

## Prerequisites

- Counting how often each letter appears, with a map or an array of 26 numbers.
- The factorial, and why n different things have n! orderings.
