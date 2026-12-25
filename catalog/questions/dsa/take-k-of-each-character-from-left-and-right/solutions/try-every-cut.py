def take_characters(s: str, k: int) -> int:
    n = len(s)
    prefix = [[0, 0, 0] for _ in range(n + 1)]
    for i, ch in enumerate(s):
        prefix[i + 1] = prefix[i][:]
        prefix[i + 1][ord(ch) - 97] += 1
    best = n + 1
    for left in range(n + 1):
        # The fewest from the right that is enough with this many from the left. n + 1 means none is.
        need_right = n + 1
        for right in range(n - left + 1):
            taken = [prefix[left][c] + prefix[n][c] - prefix[n - right][c] for c in range(3)]
            if all(taken[c] >= k for c in range(3)):
                need_right = min(need_right, right)
        first_right = n - need_right
        minutes = left + n - first_right
        best = min(best, minutes)
    return -1 if best > n else best
