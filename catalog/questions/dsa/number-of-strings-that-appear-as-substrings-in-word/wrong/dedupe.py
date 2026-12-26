def num_of_strings(patterns: list[str], word: str) -> int:
    # Wrong on purpose: a pattern listed twice is counted once.
    count = 0
    seen = set()
    for p in patterns:
        if p not in seen:
            seen.add(p)
            if p in word:
                count += 1
    return count
