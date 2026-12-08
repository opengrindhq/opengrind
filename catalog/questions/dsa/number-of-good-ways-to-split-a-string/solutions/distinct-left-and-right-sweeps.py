def num_splits(s: str) -> int:
    n = len(s)
    # right[i] is the number of different letters in s[i:].
    right = [0] * (n + 1)
    seen = set()
    for i in range(n - 1, -1, -1):
        seen.add(s[i])
        right[i] = len(seen)
    good = 0
    left = set()
    for i in range(n - 1):
        left.add(s[i])
        # The cut after position i leaves s[:i + 1] on the left and s[i + 1:] on the right.
        if len(left) == right[i + 1]:
            good += 1
    return good
