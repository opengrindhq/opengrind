def longest_common_subsequence(text1: str, text2: str) -> int:
    # Wrong on purpose: adds up shared letter counts and ignores their order.
    return sum(min(text1.count(c), text2.count(c)) for c in set(text1))
