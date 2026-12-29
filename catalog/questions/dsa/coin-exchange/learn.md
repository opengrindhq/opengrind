## Pattern

Memoized recursion. A choice depends on the same question for smaller values, and few different values ever come up.

## Key insight

The most a coin can bring is the larger of its own value and the best totals of its three smaller coins added up. That depends only on the coin's value, so each value needs settling only once.

## Questions that lead there

1. Show `question`. Is it better to keep this coin or exchange it? By how much?
2. Now start with a coin of 24. What does one exchange give? Can you do better than that?
3. So what do you need to know about the three smaller coins before you can judge the first one?
4. Which coins are never worth exchanging, so that we can stop there?
5. Show `every-exchange`, then step through it. At each step, what do its three smaller coins bring, and which choice wins? What is happening at the orange coins?
6. Does the most a coin of 3 can bring depend on where the 3 came from? What does that let you do?
7. Starting from 24, which different values can ever come up?
8. Show `boxes`, then step through it. Which three boxes does each new box read? Why does 24 count its half as 13?
9. About how many different values come up for a coin of a billion?

## Traps

- **Exchanging only once.** The new coins can be exchanged too. Let them run `one-exchange-trap`.
- **Always exchanging.** Without the choice to keep a coin, everything ends as zeros. Let them run `two-coin`.
- **No stopping case for 0.** A coin of 0 exchanges for three more zeros, forever. Let them run `zero-coin`.
- **Working out repeats again.** Let them run `billion-coin` and ask how many different values there really are.
- **An array with a place for every value.** Almost all of a billion places stay empty. Let them run `near-limit-coin`.
- **A 32-bit total.** The answer can pass 4 billion. Let them run `billion-coin` in a language with fixed-size integers.

## Prerequisites

- Recursion with a stopping case.
- Storing and looking up a value by key in a hash map.
- Division that rounds down.
