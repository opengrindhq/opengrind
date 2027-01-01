def longest_inside(s: str, start: int, end: int) -> int:
    # The longest palindrome that letters start to end can make, skipping any. 0 when there are no letters.
    if start > end:
        return 0
    n = len(s)
    under = [0] * n
    for a in range(end, start - 1, -1):
        row = [0] * n
        row[a] = 1
        for b in range(a + 1, end + 1):
            if s[a] == s[b]:
                row[b] = under[b - 1] + 2
            else:
                row[b] = max(under[b], row[b - 1])
        under = row
    return under[end]


def longest_palindrome(word1: str, word2: str) -> int:
    split = len(word1)
    s = word1 + word2
    n = len(s)
    best = 0
    for i in range(split):
        for j in range(split, n):
            first, last = s[i], s[j]
            if first == last:
                middle = longest_inside(s, i + 1, j - 1)
                length = middle + 2
                best = max(best, length)
    return best
