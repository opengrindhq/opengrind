def num_splits(s: str) -> int:
    n = len(s)
    # right[j] is the number of different letters in s[j:].
    right = [0] * (n + 1)
    seen = set()
    for j in range(n - 1, -1, -1):
        seen.add(s[j])
        right[j] = len(seen)
    good = 0
    left = set()
    for i in range(n - 1):
        left.add(s[i])
        # The cut after position i leaves s[:i + 1] on the left and s[i + 1:] on the right.
        left_count = len(left)
        right_count = right[i + 1]
        if left_count == right_count:
            good += 1
    return good
