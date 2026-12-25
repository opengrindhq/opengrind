def count_prefixes(words: list[str], s: str) -> int:
    # Wrong on purpose: keeps each different prefix once, so a repeated word is counted once.
    kept = set()
    for i in range(len(words)):
        word = words[i]
        if s.startswith(word):
            kept.add(word)
    return len(kept)
