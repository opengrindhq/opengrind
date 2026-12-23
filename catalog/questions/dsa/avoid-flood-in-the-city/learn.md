## Pattern

Greedy matching. Each repeat rain needs one dry day from a window of days, and no two rains may share a day.

## Key insight

Don't choose a lake on the dry day. Wait until a lake rains again: it needed a dry day after its last rain. Give it the earliest one still open, because the later ones are the only ones that can help lakes filled later.

## Questions that lead there

1. Show `question`. Which days could empty lake 3 before it rains again?
2. On a dry day, several lakes may be full. Which one would you empty? Let them propose a rule.
3. Show `too-early`, then step through it. What did the rule not know on the dry day?
4. When do you know for certain that a lake needed drying? What does that say about when to choose?
5. For one repeat rain, which dry days could have done the job?
6. Show `look-back`, and step to day 6. Days 3 and 5 both fit. Which one should lake 1 take, and who needs the other?
7. Can taking the earlier day ever hurt a rain that comes later?
8. Give them `rains = [5, 6, 0, 5, 6]`. Which lakes want day 2? What should we return, and why can no other plan work?
9. How many days might one search walk over? Which of them could it skip?
10. Once a dry day is used, what could it tell the next search? Show `jumps`, then step through it.

## Traps

- **Drying the lowest-numbered full lake.** Ask: "Does the lake's number tell you when it rains again?" Let them run `trap-lowest-lake`.
- **Drying the lake that was filled last.** Ask: "Which full lake does the next rain need emptied soonest?" Let them run `trap-latest-lake`.
- **Counting dry days against repeat rains only.** Ask whether every dry day comes after the first rain on the lake that needs it. Let them run `dry-before-rain`.
- **Using a dry day that comes too late.** Ask: "Does this day come before the rain it is meant for?" Let them run `dry-after-rain`.
- **Letting one dry day serve two repeat rains.** Ask: "Can the same dry day empty two lakes?" Let them run `crossed-windows`.
- **Leaving an unused dry day at -1.** Ask what the statement allows on a dry day. Let them run `dry-days-free`.

## Prerequisites

- Arrays and a single pass over them.
- A dictionary that remembers the last index of each key.
- Binary search over a sorted list.
