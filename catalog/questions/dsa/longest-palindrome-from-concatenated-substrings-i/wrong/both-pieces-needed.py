def longest_palindrome(s: str, t: str) -> int:
    # Wrong on purpose: both pieces must be non-empty, so an answer that uses only one string is never found.
    best = 0
    for i in range(len(s)):
        for j in range(i + 1, len(s) + 1):
            first = s[i:j]
            for k in range(len(t)):
                for l in range(k + 1, len(t) + 1):
                    word = first + t[k:l]
                    if len(word) > best and word == word[::-1]:
                        best = len(word)
    return best
