def longest_repeating_subsequence(text: str) -> int:
    # Wrong on purpose: adds up the spare copies of each letter and ignores their order.
    return sum(text.count(ch) - 1 for ch in set(text) if text.count(ch) > 1)
