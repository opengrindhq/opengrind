## Pattern

Turn "how many ranges hold this day" into two counts on sorted lists, each found with binary search.

## Key insight

The flowers in bloom on a day are the ones that have started, minus the ones already over. A flower that is over must have started first, so the subtraction is exact. Each count needs only a sorted list of days, not the flowers themselves.

## Questions that lead there

1. Show `question`. When is a flower in bloom on a person's day? Do its first and last days count?
2. How would you answer every person with no cleverness at all? Show `every-check`, then step through it.
3. How many checks is that for 50,000 flowers and 50,000 people?
4. Do we need to know which flowers are in bloom, or only how many?
5. How many flowers have started by day 7? How many of those are over? Show `two-counts`, then step through it.
6. Could a flower we take away be one we never counted?
7. To count the starts, do we need to know which flower each one belongs to? What about the ends?
8. If the start days are in order, where are the ones that count?
9. How do you find where they stop without looking at each one? Show `starts-search`, then step through it.
10. A flower ends on the day itself. Is it over? Show `ends-search`, and stop at the look that lands on day 7.
11. What changes for the next person, and what can we keep? Show `walk`, then step through it.

## Traps

- **Leaving out the first day.** Ask: "A flower opens the day you arrive. Do you see it?" Let them run `start-day-trap`.
- **Leaving out the last day.** Ask: "On its last day, is the flower over yet?" Let them run `end-day-trap`.
- **Sorting only the starts.** The ends don't come in order just because the starts do. Ask what the search relies on. Let them run `example-1`.
- **Worrying that the sorted lists lose the pairs.** Ask what each list is used for. It is only counted, so whose end it is makes no difference.

## Prerequisites

- Sorting a list of numbers.
- Binary search for a position in a sorted list, not only for a value.
- Time cost with a logarithm: what halving a list again and again adds up to.
