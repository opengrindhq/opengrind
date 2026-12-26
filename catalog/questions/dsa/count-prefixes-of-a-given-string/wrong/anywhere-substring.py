def count_prefixes(words: list[str], s: str) -> int:
    # Wrong on purpose: accepts a word found anywhere in s.
    return sum(1 for word in words if word in s)
