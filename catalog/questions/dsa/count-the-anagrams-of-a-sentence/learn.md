## Pattern

Counting arrangements with repeated letters: start from every order, divide out the repeats, and multiply independent counts.

## Key insight

If a letter appears `c` times, its copies can trade places in `c!` ways and the word stays the same. So every different word is counted exactly that many times. Divide the factorial of the word's length by `c!` for each letter. Words never move, so their counts multiply.

## Questions that lead there

1. Show `question`. Does the first word's order change what the second word can be?
2. Look only at `aab`. How many orders do three letters have?
3. Do those orders all spell different words? Show `every-order`, then step through it.
4. How many orders are in each row of the grid? Why is it the same for every row?
5. So how could you get 3 from 6 without listing anything?
6. Now take `mississippi`. In how many ways can its four `i`s trade places? Show `equal-letters`, then step through it.
7. We have the count of each word. How do we get the count of the sentence? Show `both-words`, then step through it.
8. Factorials get huge, so we keep remainders. What goes wrong if we divide two remainders?
9. What would a number have to do to undo "times 2!"?
10. If you know what undoes `3!`, how do you get what undoes `2!`? Show `undo`, then step through it.

## Traps

- **Counting every order.** Ask what happens when the two `a`s in `aab` trade places. Let them run `unequal-repeats`.
- **Dividing the remainders.** Ask whether a remainder must still divide evenly. Let them run `one-letter-repeated`, where integer division gives 0.
- **Letting letters cross between words.** Ask whether a letter can leave its word. Let them run `pair-of-words`.
- **Factorials only up to the first word's length.** Ask which word is the longest. Let them run `short-then-long`.

## Prerequisites

- Factorials: the number of ways to order different things.
- Counting letters with a hash map or an array of 26.
- Remainders: adding and multiplying them works, dividing doesn't.
