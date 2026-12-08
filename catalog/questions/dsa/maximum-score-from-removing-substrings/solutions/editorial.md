## Strip the valuable pair with a stack

Scan the string once, left to right, with a stack of the letters not yet removed. For each letter:

- If it is `b`, the valuable pair is `ab`, and the top of the stack is `a`, then the two cancel: pop the `a`, and add `x` points.
- Otherwise push the letter.

When the scan ends, no `ab` is left in the stack. Then run the same scan on the stack's contents for `ba`, adding `y` points for each. Each letter is pushed and popped at most once in each scan, so the time is O(n) and the space is O(n).

The valuable pair goes first because trading a cheaper removal for a valuable one never loses points: the valuable removal uses the same letters and scores more. After the first scan the leftover has no `ab` in it, so it is a run of `b`s followed by a run of `a`s, and the `ba` scan takes as many pairs as it can.

Walk through the first example, `s = "abba"`, `x = 3`, `y = 2`. Here `ab` is the valuable pair.

| Letter | Stack before | Action | Stack after | Points |
|---|---|---|---|---|
| a | [] | push | [a] | 0 |
| b | [a] | top is a, so cancel | [] | 3 |
| b | [] | push | [b] | 3 |
| a | [b] | push | [b, a] | 3 |

Then the `ba` scan runs on `[b, a]`: the `a` meets the `b` on top, so they cancel for 2 more. The total is 3 + 2 = 5.
