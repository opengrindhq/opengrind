def longest_palindrome(word1: str, word2: str) -> int:
    # Wrong on purpose: the longest palindrome in the joined words, with no letter required from each word.
    s = word1 + word2
    n = len(s)
    below = [0] * n
    for i in range(n - 1, -1, -1):
        row = [0] * n
        row[i] = 1
        for j in range(i + 1, n):
            if s[i] == s[j]:
                row[j] = below[j - 1] + 2
            else:
                row[j] = max(below[j], row[j - 1])
        below = row
    return below[n - 1]
