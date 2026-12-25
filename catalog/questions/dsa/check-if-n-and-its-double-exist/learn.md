## Pattern

One pass over the list, looking up each value's partner among the values already seen.

## Key insight

Only two values can pair with `x`: its double and its half. A pair is complete when its second value arrives, so asking for both among the earlier values finds every pair.

## Questions that lead there

1. Show `question`. How would you find the answer with no cleverness at all?
2. Show `every-pair`, then step through it. How many pairs does one comparison settle?
3. Why are the cells on the diagonal dotted? What would the 0 do without that rule?
4. Take one value, the 4. Which values could pair with it?
5. How could you tell whether one of those came earlier, without scanning back?
6. Show `both-questions`, then step through it. When a value finds nothing, which pairs does it rule out?
7. Why does the 5 ask only one question?
8. The 6 needs a 3, and the 3 comes later. Why is that pair not missed?
9. Suppose each value asks only for its double. What happens on the list 7, 14, 2? Show `double-only`, then `half-first`.
10. Should a value join the set before or after it asks? What does a single 0 do in each case?

## Traps

- **Checking only the double.** Ask: "What if the half comes first?" Let them run `half-first`.
- **Putting every value in the set first.** Ask: "Can a single zero find itself?" Let them run `zero-trap`.
- **Halving odd values.** Ask: "What does integer division make of 3 divided by 2?" Let them run `min-size-odd-half`. For negative odd values, use `negative-odd-floor` where division rounds down and `negative-odd-trunc` where it rounds toward zero. In JavaScript, plain division gives 1.5, so this mistake does no harm there.

## Prerequisites

- Arrays and a single pass over them.
- Sets, and what it costs to check whether a value is in one.
