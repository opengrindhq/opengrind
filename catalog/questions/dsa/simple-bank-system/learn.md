## Pattern

Keep the current state in a list you can reach by number, and make each request all or nothing: every check first, then the changes.

## Key insight

An account number says where its balance is, so nothing is searched. A request that does all its checks before its first change can never stop halfway.

## Questions that lead there

1. Show `question`. After the deposit and the transfer, what does each account hold? Why is taking out 28 refused and 26 allowed?
2. What does the bank have to remember between requests? Does it need the old requests?
3. The accounts are numbered 1 to `n` with no gaps. Given a number, how do you get to its balance without searching?
4. What can make a withdrawal fail? What about a deposit?
5. A transfer involves two accounts. List everything that has to be true before it may go through.
6. When a request is refused, what must the balances look like afterwards?
7. So where do the checks go, and where do the changes go? Show `check-then-change`, then step through it. Before each step, ask whether the call will be refused.
8. In that run, account 3 pays itself. Why does the code need no special case for it?
9. What if the money is taken out before the second account is checked? Show `money-lost`, then step through it. Which call does the damage, and which call shows it?

## Traps

- **Taking the money before every check has passed.** The transfer returns false, but the money is gone. Ask: "What does account 1 hold after the refused transfer?" Let them run `accounts-out-of-range`.
- **Refusing a request for the whole balance.** Ask: "An account holds 30. May it pay out 30?" Let them run `exact-withdraw`.
- **Checking only the upper end of the range.** Ask what the code does with account 0. Let them run `accounts-out-of-range`: its first call is a deposit to account 0.
- **Refusing a transfer from an account to itself.** Ask what the statement says about it. Let them run `self-transfer`.
- **Working out both new balances from the old ones, then writing both.** For one account paying itself, the second write covers the first and money appears. Let them run `example-3`, where account 3 pays itself and is then asked for 21.

## Prerequisites

- A class that keeps values between calls.
- Reading and changing a list by position, with positions starting at 0.
- 64-bit integers, since balances go past 10^12.
