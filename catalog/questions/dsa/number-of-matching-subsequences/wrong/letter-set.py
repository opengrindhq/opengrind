def num_matching_subseq(s: str, words: list[str]) -> int:
    # Wrong on purpose: a word counts when all its letters appear in s, ignoring their order.
    letters = set(s)
    return sum(1 for word in words if set(word) <= letters)
