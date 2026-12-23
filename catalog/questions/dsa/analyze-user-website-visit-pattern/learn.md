## Pattern

Count each candidate once per group. Collect a set of candidates for each group, then add one to a total for each item in each set.

## Key insight

A user who matches a pattern many times is still one user for that pattern. Keep one set of patterns per user, so repeats collapse before any counting happens.

## Questions that lead there

1. Show `question`. Read off Kim's visits in order. Which three-page patterns does Kim match?
2. How would you list every pattern one user matches, without missing any?
3. Could we just add one for every pick? Show `count-matches`, then step through it. Which pattern wins, and who made most of its matches?
4. If a user repeats a pattern, how many users does that pattern gain?
5. Where should a user's patterns go so that repeats don't add up? Show `pick-three`, then step through it. What does a cross mean?
6. Ann and Bob both hold `ads, blog, cart`. Why isn't the second one crossed out?
7. What does each user now add to the totals? Show `count-users`, then step through it.
8. Two patterns tie on users. Which rule decides? Show `break-tie`, then step through it.
9. One user makes all 50 visits. About how many picks is that?

## Traps

- **Counting raw matches.** Ask how many users match the pattern, not how many times. Let them run `repeat-user-trap`.
- **Requiring visits side by side.** Ask whether a visit in between changes the match. Let them run `gaps-between-visits`.
- **Taking the first tie found.** Ask what the statement says about ties. Let them run `lex-tie-two-users`.
- **Taking the smallest pattern before checking its total.** Dictionary order only breaks ties. Let them run `lex-smaller-loses`.

## Prerequisites

- Hash maps and sets.
- Three nested loops that pick items in order.
