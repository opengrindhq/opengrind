def partition(s):
    # Wrong on purpose: at each front, only the longest palindrome is tried, so shorter cuts are never found.
    if not s:
        return [[]]
    for end in range(len(s), 0, -1):
        piece = s[:end]
        if piece == piece[::-1]:
            return [[piece] + rest for rest in partition(s[end:])]
    return []
