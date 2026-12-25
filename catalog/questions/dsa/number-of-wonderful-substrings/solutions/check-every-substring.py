def wonderful_substrings(word: str) -> int:
    count = 0
    n = len(word)
    for start in range(n):
        odd = 0  # one bit per letter: 1 when its count in the substring is odd
        for end in range(start, n):
            odd ^= 1 << (ord(word[end]) - ord("a"))
            # Removing the lowest 1 leaves nothing when at most one letter is odd.
            if odd & (odd - 1) == 0:
                count += 1
    return count
