def take_characters(s: str, k: int) -> int:
    n = len(s)
    prefix = [[0, 0, 0] for _ in range(n + 1)]
    for i, ch in enumerate(s):
        prefix[i + 1] = prefix[i][:]
        prefix[i + 1][ord(ch) - 97] += 1
    best = None
    for left in range(n + 1):
        for right in range(n - left + 1):
            taken = [prefix[left][c] + prefix[n][c] - prefix[n - right][c] for c in range(3)]
            if all(taken[c] >= k for c in range(3)):
                if best is None or left + right < best:
                    best = left + right
    return -1 if best is None else best
