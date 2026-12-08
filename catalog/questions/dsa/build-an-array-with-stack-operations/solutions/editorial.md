## Walk the stream up to the last target value

Keep a pointer `want` into the target, starting at its first value. Read the stream from 1 in order, and for each number:

1. Push it. Record `"Push"`.
2. If it equals `target[want]`, it stays: move the pointer on to the next target value.
3. Otherwise it is a gap, so pop it straight away. Record `"Pop"`.

Stop once the number read is the last target value. At that point the stack holds exactly the target, so nothing more is read.

The target values are the only numbers that stay, and they arrive in increasing order, so the pointer never has to go backwards. The loop runs once for each number up to the last target value, which is at most n, so the time is O(n). The moves it records are the only extra space, and there are at most about twice n of them.

Walk through the first example, `target = [2, 4]`, `n = 5`:

| Number | Action | Recorded | Stack after |
|---|---|---|---|
| 1 | Push, not wanted, so pop | Push, Pop | [] |
| 2 | Push, matches 2, keep | Push | [2] |
| 3 | Push, not wanted, so pop | Push, Pop | [2] |
| 4 | Push, matches 4, keep | Push | [2, 4] |

The stack now equals the target, so the walk stops at 4 and never reads 5. The moves are Push, Pop, Push, Push, Pop, Push.

With these small limits a plain simulation is fast enough, so the stop rule is the part that matters.
