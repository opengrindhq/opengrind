def longest_common_subsequence(text1: str, text2: str) -> int:
    def is_subsequence(small: list[str], big: str) -> bool:
        rest = iter(big)
        return all(letter in rest for letter in small)

    best = 0
    m = len(text1)
    for mask in range(1 << m):
        kept = [text1[i] for i in range(m) if mask >> i & 1]
        if len(kept) > best and is_subsequence(kept, text2):
            best = len(kept)
    return best
