## Try every place for the three dots

The digits don't say where one part ends and the next begins. In `19216801`, the first part could be `1`, `19` or `192`, and we must return every choice that works out.

The simplest way is to try every place for the dots. Three dots go into three different gaps between digits. Each choice cuts the string into four parts. Keep it when every part has one to three digits, is at most 255, and has no extra zero in front.

The picture below does this for `00256`, which has only four ways to place the dots.

<figure data-figure="every-cut"></figure>

It is correct, because no way is skipped. But look at the last step. The first part is already bad, and we still cut the other three. For 20 digits there are 969 ways to place the dots, and each one is built in full before it is checked.

For `n` digits there are O(n³) ways, and cutting each one copies `n` digits. That is O(n⁴) time. The parts being checked take O(n) space, besides the answers.

## Fill the parts left to right, undoing each choice

A bad part can't be saved by the parts after it. So check each part the moment it is chosen, and never go on from a bad one.

If the part is allowed, take it. What is left is the same question, with fewer digits and one part fewer. So `place(start)` does one job: choose the part that starts at `start`. It tries one digit, then two, then three. For each allowed part, it adds the part to `parts`, calls itself on the digits after it, then takes the part back out.

A call that finds four parts already in `parts` stops. It saves the address only if every digit is used.

Trying a choice, following it, then undoing it is called backtracking. The picture below runs it on `00256`. Watch the red boxes: nothing grows under them.

<figure data-figure="one-part"></figure>

### Why nothing is missed

Every address has a first part of one, two or three digits, and the search tries all three. It drops one only when that part breaks a rule, and then no address could start with it. The same holds for each part after that. No address is saved twice, because two different addresses differ at some part, and there the search takes different branches.

Four slips break it:

- **Forgetting the zero rule.** `01` has a small value, but it is not allowed. On `010010`, the search would also return `01.0.0.10`.
- **Banning every part that starts with `0`.** The part `0` is fine on its own. On `7007`, this ban loses the only address, `7.0.0.7`.
- **Saving at four parts without checking the digits left.** On `1234567`, that would return `1.2.3.4` and lose the `567`.
- **Not taking the part back out.** There is one list, `parts`, shared by every call. After the first four parts it only grows, so it never holds exactly four again, and on `1234567` nothing is ever found.

### Cost

There are at most 3 first parts, then 9 second parts, 27 third parts and 81 fourth parts. So the search tries at most 120 parts, however long the string is. Each has at most three digits to check, so the time is O(1).

The space is O(1) besides the answers: at most four parts are held at once, and the calls go at most five deep.

One more saving is possible. A part holds at most three digits, so four parts hold at most twelve. A longer string can return an empty list at once.
