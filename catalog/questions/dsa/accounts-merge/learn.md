## Pattern

Grouping by links. Items join whenever they share something, and a link can pass through other items. Union-find keeps the groups while the links arrive.

## Key insight

All the emails in one account belong to one person. So join each email's group to the group of the account's first email. A group is known by its root, so one new arrow from root to root moves a whole group.

## Questions that lead there

1. Show `question`. All four accounts say Zoe. How many people are there, and how can you tell?
2. Read the accounts one at a time. What would you keep for each person found so far? Show `touched`, then step through it.
3. The last account shares an email with two groups. What must happen to them?
4. What if it stopped at the first group that matched? Show `first-match`, and step to the end.
5. With thousands of groups, each account asks every one of them. How could an email name its own group?
6. Show `join`, and step through the first three accounts. Where do you end up if you follow the arrows from an email?
7. The last account holds an email from an earlier group. Which box needs a new arrow, so that its whole group moves?
8. Why is it enough to join each email to the first one in its account?
9. Every email is read. How do you get the merged accounts from the arrows?

## Traps

- **Joining only the first group found.** Ask: "What happens when one account touches two groups?" Let them run `bridge-trap`.
- **Treating the name as the person.** Ask: "What do two Priyas with no common email have in common?" Let them run `same-name-trap`.
- **Moving the email instead of its root.** Ask: "If only this email moves, who is left behind?" Step the arrows picture through the last account.
- **Forgetting an account with a single email.** It has nothing to join, but it is still a person. Let them run `one-email`.

## Prerequisites

- Hash maps with strings as keys.
- Following a chain of links until it stops.
- Sorting a list of strings.
