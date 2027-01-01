## Pattern

Walk the events once, in order, and remember the state each one depends on: who has arrived, and who holds a computer now.

## Key insight

Only a person who took a computer gives one back. So a departure must check who is leaving, not just lower a count.

## Questions that lead there

1. Show `question`. The same number is there twice. What does each of its two places mean?
2. You reach a number partway along the row. How can you tell whether that person is arriving or leaving?
3. Show `look-back`, then step through it. What happens to the number of checks as we move right?
4. What could you remember, so you never have to look back?
5. At an arrival, what else do you need to know to decide whether the person gets a computer?
6. Would one number, the busy count, be enough? Show `count-only` and step to where 8 leaves. Who really holds the computers at that moment?
7. So what must you check at a departure before you free a computer?
8. Show `track-seated`, then step through it. Why does the busy count stay still when 8 leaves, but drop when 5 leaves?
9. What does each visit cost now, and how much do we store?

## Traps

- **Freeing a computer at every departure.** Ask: "Did this person ever have one?" Let them run `trap-departure-of-turned`.
- **Using only the group of computer holders to tell arrivals from departures.** A person who was turned away isn't in it, so their departure looks like a second arrival. Let them run `turned-away-then-free`.
- **Adding a turned-away person to the group of holders.** The group grows larger than the number of computers, and its size stops being the busy count. Let them run `freed-then-reused`.
- **Never freeing anything.** Taking the number of people minus the number of computers ignores computers that come free. Let them run `example-2`.

## Prerequisites

- Walking an array once with a loop.
- A hash set: adding, removing and checking a value in constant time on average.
