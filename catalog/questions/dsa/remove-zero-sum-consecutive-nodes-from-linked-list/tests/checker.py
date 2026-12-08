"""Accepts any list that the repeated deletion can leave behind.

A kept node at index i is followed by a kept node at index j only if the nodes strictly between them add up to zero,
and the same holds before the first kept node and after the last. With running sums P (P[t] is the sum of the first
t values), a gap is zero-sum exactly when the two running sums match. The result itself must contain no run of
consecutive values that adds up to zero.
"""


def check(args, expected, actual):
    values = list(args["head"])
    n = len(values)
    out = list(actual)
    for start in range(len(out)):
        total = 0
        for end in range(start, len(out)):
            total += out[end]
            if total == 0:
                return False
    prefix = [0]
    for v in values:
        prefix.append(prefix[-1] + v)
    if not out:
        return prefix[n] == 0
    # Positions where the first kept node can sit: everything before it must add up to zero.
    current = [i for i in range(n) if values[i] == out[0] and prefix[i] == 0]
    for k in range(1, len(out)):
        # The earliest kept position that can precede each running sum. A later node j can follow it if its gap is zero-sum.
        first_at = {}
        for i in current:
            first_at.setdefault(prefix[i + 1], i)
        current = [j for j in range(n) if values[j] == out[k] and prefix[j] in first_at and first_at[prefix[j]] < j]
        if not current:
            return False
    return any(prefix[i + 1] == prefix[n] for i in current)
