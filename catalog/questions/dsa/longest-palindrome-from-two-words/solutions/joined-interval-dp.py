def longest_palindrome(word1: str, word2: str) -> int:
    split = len(word1)
    s = word1 + word2
    n = len(s)
    best = 0
    under = [0] * n  # the row for the stretches that start one letter later
    for i in range(n - 1, -1, -1):
        first = s[i]
        row = [0] * n
        row[i] = 1
        for j in range(i + 1, n):
            last = s[j]
            if first == last:
                inside = under[j - 1]
                row[j] = inside + 2
            else:
                # Both ends can't stay: drop the first (below) or the last (left).
                below, left = under[j], row[j - 1]
                row[j] = below if below > left else left
            # Only a pair with its first letter in word1 and its last in word2 may score.
            scores = first == last and i < split <= j
            if scores and row[j] > best:
                best = row[j]
        under = row
    return best
