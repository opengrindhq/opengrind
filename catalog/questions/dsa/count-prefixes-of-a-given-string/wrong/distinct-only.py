def count_prefixes(words: list[str], s: str) -> int:
    # Wrong on purpose: counts each distinct prefix once, even when it appears twice.
    return len({word for word in words if s.startswith(word)})
