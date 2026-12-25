def is_k_palindrome(s: str, k: int) -> bool:
    n = len(s)
    # next_row[j]: the most letters we can keep from the piece s[i + 1..j]. An empty piece keeps 0.
    next_row = [0] * n
    for i in range(n - 1, -1, -1):
        first = s[i]
        cur = [0] * n
        cur[i] = 1
        for j in range(i + 1, n):
            last = s[j]
            inside, below, left = next_row[j - 1], next_row[j], cur[j - 1]
            if first == last:
                # Keep both ends around the best of the piece between them.
                cur[j] = inside + 2
            else:
                # Both ends can't stay: drop the first (below) or the last (left).
                cur[j] = max(below, left)
        next_row = cur
    kept = next_row[n - 1]
    removed = n - kept
    return removed <= k
