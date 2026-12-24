## Pattern

Sort, then two pointers from opposite ends: every step fills one boat with the heaviest person left.

## Key insight

The heaviest person needs a boat no matter what. The lightest person is the only partner worth checking. If the lightest is too heavy for that boat, so is everyone else. If the lightest fits, sharing never costs a boat, because any other plan can swap partners and still fit.

## Questions that lead there

1. Show `question`. How many boats would you need if everyone could share? What stops that?
2. Who is the hardest person to place, and what do we know about their boat?
3. How would you find that person a partner with no cleverness? Show `scan`, then step through it.
4. How many people does the first step look at, and which one of them settled that nobody fits?
5. If the lightest person does fit, could it be a mistake to use them now? Show `swap`. Why does the 3 fit with the 6?
6. So how many people must we check for each boat? What order makes both of them quick to find?
7. Show `close-in`, then step through it. When 2 and 9 are too heavy, who leaves and who stays?
8. What happens when only one person is left?

## Traps

- **Pairing neighbours in weight order.** Ask which person a heavy one should ride with. Let them run `neighbours-trap`.
- **Treating the limit as exclusive.** Ask whether a boat holds a total equal to its limit. Let them run `limit-equal-trap`.
- **Moving the light marker when the pair doesn't fit.** That person is left on the bank. Let them run `heavy-first`.
- **Stopping when the markers meet.** The last person never gets a boat. Let them run `single-person`.

## Prerequisites

- Sorting a list of numbers.
- Two indices that move toward each other, and when the loop ends.
- Saying why swapping one choice for another can't make a plan worse.
