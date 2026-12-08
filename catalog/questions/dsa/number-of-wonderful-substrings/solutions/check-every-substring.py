def wonderful_substrings(word: str) -> int:
    count = 0
    n = len(word)
    for start in range(n):
        odd = 0
        for end in range(start, n):
            odd ^= 1 << (ord(word[end]) - ord("a"))
            # The substring is wonderful when its odd-letter flags have zero or one bit set.
            if odd & (odd - 1) == 0:
                count += 1
    return count
