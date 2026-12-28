## Pattern

Build the next larger number: keep the longest front part, raise one digit, and fill the rest as small as possible. A small table says whether the rest can be filled.

## Key insight

Numbers that keep more of `num` are always smaller. So try the longest kept part first, and stop at the first choice whose missing primes fit in the free places.

## Questions that lead there

1. Show `question`. Why is every number from 3907 to 3910 ruled out at once?
2. Which primes can a digit hold? What does that say about `t = 11`?
3. For `t = 120`, how many twos, threes and fives must the digits hold?
4. What are the smallest numbers above 3987? Show `order` and step through it. Why is every row larger than the one above?
5. So which row do you search first, and when can you stop?
6. You raised a digit and some places are free. What do you need to know to say whether this choice can be finished?
7. Only one digit holds a five, and only one holds a seven. Which digits can supply two twos and a three? Which way is shortest?
8. Show `pack`, then step through it. Before each step, ask which digits belong in the next box.
9. Show `search`, then step through it. Before each step, ask how many digits are needed and how many places are free.
10. A place is left over. Which digit goes there, and at which end?
11. What if every digit of `num` is 9? Show `longer`.

## Traps

- **Keeping a 0 from the given number.** Ask: "What is the digit product of a number that starts with 390?" Let them run `example-2`.
- **Looking only at numbers of the same length.** Ask: "What comes after 99?" Let them run `nines-need-longer`.
- **Trying only the next digit up.** In 1357, raising the 5 by one doesn't help, but raising it to 9 does. Let them run `tail-raise`.
- **Putting the needed digits in the wrong order.** The fives and sevens must be sorted in with the others. Let them run `example-4`.
- **Putting the spare 1s at the end.** Ask which place counts most. Let them run `example-3`.
- **Building with 2s and 3s alone.** That uses more digits than needed, so good choices look too long. Let them run `gap-search`.

## Prerequisites

- Breaking a number into primes by dividing.
- Comparing two numbers of the same length from the left.
- Filling a table where each box uses boxes already filled.
