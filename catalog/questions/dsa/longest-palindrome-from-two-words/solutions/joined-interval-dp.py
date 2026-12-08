def longest_palindrome(word1: str, word2: str) -> int:
    split = len(word1)
    s = word1 + word2
    n = len(s)
    best = 0
    below = [0] * n  # the row for the stretch starting one letter later
    for i in range(n - 1, -1, -1):
        row = [0] * n
        row[i] = 1
        for j in range(i + 1, n):
            if s[i] == s[j]:
                row[j] = below[j - 1] + 2
                # Only a pair with its left letter in word1 and its right letter in word2 may score.
                if i < split <= j and row[j] > best:
                    best = row[j]
            else:
                row[j] = max(below[j], row[j - 1])
        below = row
    return best
