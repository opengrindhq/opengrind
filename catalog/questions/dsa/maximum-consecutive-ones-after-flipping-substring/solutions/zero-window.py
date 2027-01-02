def max_consecutive_ones(s: str, k: int) -> int:
    if '0' not in s:
        return len(s)
    # Zero positions, with -1 and len(s) standing in for the two edges of the string.
    zeros = [-1] + [i for i, c in enumerate(s) if c == '0'] + [len(s)]
    best = 0
    left = 1
    for right in range(1, len(zeros) - 1):
        first = zeros[left]
        last = zeros[right]
        # One stretch must reach from the first zero of the group to the last.
        while last - first + 1 > k:
            left += 1
            first = zeros[left]
        before = zeros[left - 1]
        after = zeros[right + 1]
        length = after - before - 1  # the boxes strictly between the two zeros left alone
        best = max(best, length)
    return best
