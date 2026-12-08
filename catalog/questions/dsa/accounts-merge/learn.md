## Pattern

Grouping by a link. Items are joined whenever they share something, and the link can pass through other items. Once every link is known, each group is a person.

## Key insight

Two emails in one account belong to the same person. So a link between emails is enough to find every person's group, and the groups can be joined as the accounts arrive. Tracking which group each email is in, and merging groups when a link appears, handles chains and loops without rebuilding anything.

## Questions that lead there

1. If account A shares an email with B, and B shares one with C, must A and C be one person?
2. When a new account links two groups that were already separate, what should happen to them?
3. Do two accounts with the same name have to be the same person? What would make them one?
4. How many times does each email need to be looked at after it has been joined?
5. What is the smallest structure that can tell you which group an email belongs to?

## Traps

- **Joining only to the first group found.** Ask: "What happens when one account touches two groups?" Let them run `bridge-trap`.
- **Treating the name as the person.** Ask: "What do two Priyas with no common email have in common?" Let them run `same-name-trap`.

## Prerequisites

- Hash maps keyed by strings.
- Connected groups and what it means to join them.
- Sorting a list of strings.
