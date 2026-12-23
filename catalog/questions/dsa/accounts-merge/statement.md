You are given a list of accounts. Each account is a list of strings: the owner's name first, then one or more email addresses.

Two accounts that share an email address belong to the same person. The link can run through other accounts: if A shares an email with B, and B shares one with C, then A, B and C are one person, even if A and C share nothing. Every account of one person has the same name. But two people can share a name too, so accounts with the same name and no such link are different people.

In the fourth example, below, all four accounts say Zoe, but they belong to two people.

<figure data-figure="question"></figure>

Merge the accounts of each person into one: the name first, then all of that person's emails, sorted and without repeats. Sort by character code, so `Z` comes before `a`. Emails are compared exactly, so `Bo@t.io` and `bo@t.io` are different addresses. Return the merged accounts in any order.

## Constraints

- `1 <= accounts.length <= 1000`
- `2 <= accounts[i].length <= 10`
- `1 <= accounts[i][j].length <= 30`
- `accounts[i][0]` consists of English letters.
- `accounts[i][j]` (for `j > 0`) is a valid email address.
