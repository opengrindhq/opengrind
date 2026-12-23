## Pattern

Greedy: one pass with two counts, and one safe choice at each $20.

## Key insight

When a $20 needs change, hand over a $10 and a $5 if the till has both. That keeps two more $5s, and two $5s can do anything a $10 could do later.

## Questions that lead there

1. Show `question`. What change does each kind of bill need?
2. Which bills can ever be given back? So what does the till need to remember?
3. A $20 needs $15. How many ways are there to pay it?
4. Try three $5s first. Show `fives-run-out`, then step through it. Stop at the $20 and ask who the $10 left in the till can help.
5. Show `two-ways` up to the two ways. What does each way leave in the till?
6. Which later customers can two $5s pay? Which can a $10 pay? Now show the next customer.
7. So which way should a $20 be paid? Show `ten-first`, then step through it.
8. Could keeping the $10 ever have been better? What would two $5s do in its place?
9. What if there is no $10 in the till? Show `no-ten`, then step through it.

## Traps

- **Paying a $20 with three $5s first.** Ask what the next $10 customer needs. Let them run `fives-first-trap`.
- **Never using the $10s as change.** Ask what the $10 you were paid can do for a $20. Let them run `ten-then-twenty`.
- **Giving the $10 without checking for a $5.** The two go together, because $15 is owed. Ask what a till with a $10 and no $5 can do. Let them run `late-failure`.
- **Forgetting the three $5s.** Ask what a $20 takes when no one has paid with a $10. Let them run `three-fives-fallback`.

## Prerequisites

- Walking a list one item at a time while keeping counts.
- Saying why a choice is safe by comparing what each option leaves behind.
