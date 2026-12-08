## Pattern

Find the closest pair among many values that live on a circle. Here the circle is one day, and it has 1440 minutes.

## Key insight

Once each time is a number of minutes, the closest pair always sits next to each other when the values are put in order. The only pair that is not next to each other in that order is the pair that crosses midnight, and it is the gap from the last value back round to the first. There are only 1440 possible minutes, so if two times match, the answer is 0 straight away.

## Questions that lead there

1. How many minutes is each time after midnight?
2. If you put the minutes in order, which pairs could be the closest?
3. Is there a pair that is not next to each other in that order? Which one?
4. How many distinct minutes can a day have? What does that say about a long list?
5. Do you need to sort at all, if you already know the minutes are small whole numbers?

## Traps

- **Forgetting midnight.** Ask: "What is the gap between 23:50 and 00:10?" Let them run `across-midnight`.
- **Dropping repeats.** Ask what the answer is when two entries are the same time. Let them run `repeated-time`.
- **Comparing neighbours in the order given.** The list is not sorted, so neighbours in the list are not neighbours on the clock. Let them run `unsorted-times`.
- **The very end of the day.** Ask what the gap is between 23:59 and 00:01. Let them run `value-limits-pair`.

## Prerequisites

- Converting `HH:MM` text to a number of minutes.
- Sorting a list of numbers.
- Thinking about a circle: the gap from the last item back to the first.
