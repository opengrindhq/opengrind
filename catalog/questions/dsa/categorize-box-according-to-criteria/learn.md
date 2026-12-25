## Pattern

Answer each yes-or-no question on its own, then choose the result from the pair of answers.

## Key insight

The label depends on two facts only: is the box bulky, and is it heavy? Each is worked out once. Every pair of answers has exactly one label, so one label is always left.

## Questions that lead there

1. Show `question`. How many ways can a box be bulky? How many ways can it be heavy?
2. What would you write first? If they write four long conditions, ask how many times each rule is typed.
3. Show `volume-only` at its start. Which number does this idea never look at, and could it matter? Then step through it.
4. To know whether any side reaches 10000, do you have to check all three against 10000?
5. Show `two-answers` at its start. If the box is bulky, which labels can't be right?
6. Step through `two-answers`. At each step, ask which labels are about to be crossed out.
7. Why is exactly one label left, whatever the box?
8. The mass is exactly 100. What does "100 or more" say about it?
9. How large can the volume get? Show `wrapped`, then step through it. Which number did the code really compare?

## Traps

- **Bulky from the volume only.** Ask: "Is one long side enough?" Let them run `side-exactly-10000`.
- **Using `>` for the mass.** Ask: "Does 100 or more include 100?" Let them run `mass-exactly-100`.
- **A volume kept in 32 bits.** Ask: "What is the largest number your integer holds?" Let them run `volume-wraps-in-32-bits`.
- **Asking for bulky before both.** Ask: "Your code returns at the first match. What does a bulky and heavy box get?" Let them run `both-labels`.

## Prerequisites

- Comparisons, and joining them with "and" and "or".
- The largest number a 32-bit integer holds.
