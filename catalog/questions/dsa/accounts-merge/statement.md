You are given a list of accounts. Each account is a list of strings. The first string is the owner's name, and the rest are email addresses on that account.

Two accounts belong to the same person when they share at least one email address. The link can run through other accounts: if account A shares an email with B, and B shares an email with C, then A, B and C are one person, even if A and C share nothing. Accounts with the same name but no shared email, directly or through other accounts, are different people. Every account of one person has the same name.

Merge the accounts of each person into one account. A merged account is a list: the name first, then every email address of that person, sorted in ascending order by character code (so `Z` comes before `a`) and without repeats. Emails are compared exactly, so `Bo@t.io` and `bo@t.io` are different addresses. Return the merged accounts in any order.

## Constraints

- `1 <= accounts.length <= 1000`
- `2 <= accounts[i].length <= 10`
- `1 <= accounts[i][j].length <= 30`
- `accounts[i][0]` consists of English letters.
- `accounts[i][j]` (for `j > 0`) is a valid email address.
