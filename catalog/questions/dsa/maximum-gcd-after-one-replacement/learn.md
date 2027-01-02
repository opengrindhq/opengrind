## Pattern

Try each possible answer from the top down, and test it by adding up counts at its multiples.

## Key insight

The element that changes can become `d` itself. So `d` is reachable when at least `N - 1` elements are already multiples of `d`, and `d` is at most `M`.

## Questions that lead there

1. Show `question`. Which element would you change here, and to what?
2. How many changes are there to try, if you try them all?
3. Say someone claims the new GCD is 4. What must be true of the elements you didn't change?
4. How many elements may fail that test? What would you replace the failing one with?
5. Which values of `d` are worth testing? What does `M` rule out, and what does the untouched GCD rule out?
6. In which order would you test them, and when can you stop? Show `remainders`, then step through it.
7. How much work is one row when the array has 100,000 elements?
8. Which values can be multiples of 6 at all? If you knew how many elements have each value, where would you look? Show `jump-counts`, then step through it.
9. What if no candidate reaches `N - 1`? Show `keep-array`, then step through it.
10. What changes when the array has one element?

## Traps

- **Testing candidates above `M`.** Ask: "Can the replacement be that large?" Let them run `bound-not-divisor`.
- **Always replacing with `M`.** Ask which divisors `M` shares with the others. `bound-not-divisor` catches this too.
- **Starting the best answer at 1.** Ask what the GCD is before any change. Let them run `example-2`.
- **Treating one element like the rest.** Ask what the GCD is after the only element is replaced. Let them run `lone-two`.
- **Marking values as present, not counting them.** Ask how many elements three equal 6s are. Let them run `example-3`.

## Prerequisites

- The GCD of a list, and that a common divisor of all elements divides their GCD.
- Counting values in an array indexed by value.
