## Pattern

Work out who is forced to change, keep them in a set, then try every option and count.

## Key insight

Two friends with no shared language must both end up knowing the taught one. So a language costs one lesson for each such user who lacks it, counted once.

## Questions that lead there

1. Show `question`. Which friends can talk already, and which can't?
2. Show `one-pair` with only the pair. We teach one language. Which language will these two share afterwards?
3. So who has to know it? Now show the next part: we teach a language neither knows. Who learns it?
4. What if one of them knows it already? Show the last part.
5. Which users should we collect, then? Show `find-needy` and step through it.
6. User 4 is in three failing friendships. How many lessons can user 4 need?
7. What about users 3 and 5? Would a lesson for them help anyone?
8. Pick a language. How do you work out its cost from the set? Show `price-languages` and step through it.
9. Why can no plan teach fewer users than that count?

## Traps

- **Adding up lessons for each friendship.** A user in two failing friendships is charged twice. Let them run `shared-user-twice`: it returns 2, and the answer is 1. Then show the picture called counted-twice.
- **Teaching the language most users know.** Ask whether the users who know it needed anything. On `example-4` language 1 is the most widely known and costs 3. Language 3 costs 2.
- **Counting everyone who lacks the language.** Users who can already talk to all their friends need no lesson. On `example-1` this returns 2, and the answer is 1.

## Prerequisites

- Sets: adding an item twice keeps one copy.
- Checking whether two sets have an item in common.
