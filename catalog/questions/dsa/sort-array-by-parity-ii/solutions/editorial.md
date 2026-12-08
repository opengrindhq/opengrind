## Walk the even slots and fix each mismatch

Split the positions into two groups: even indices, which must hold even values, and odd indices, which must hold odd values. Walk the even indices from the front. Whenever an even index holds an odd value, it needs an even value from an odd index.

Keep a second pointer on the odd indices. Move it forward until it reaches an odd index that holds an even value, then exchange the two values. The odd indices the pointer passes already hold odd values, so they never need to be looked at again. The two pointers only move forward, and each one stops at the end of the list.

This takes O(n) time. The version above makes a copy, so it uses O(n) space. Doing the exchanges in the original list uses O(1) extra space, which is the follow-up in the interview.

Walking through `nums = [9, 4, 7, 10]`:

| Even index | Value | Odd pointer | Action | Result |
|---|---|---|---|---|
| 0 | 9 (odd) | 1 (holds 4, even) | exchange | [4, 9, 7, 10] |
| 2 | 7 (odd) | 1 (holds 9, odd), so move to 3 (holds 10, even) | exchange | [4, 9, 10, 7] |

Both even indices now hold even values, so the result is valid.
