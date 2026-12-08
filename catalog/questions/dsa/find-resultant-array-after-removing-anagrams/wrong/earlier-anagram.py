def remove_anagrams(words: list[str]) -> list[str]:
    kept = []
    for word in words:
        if all(sorted(word) != sorted(earlier) for earlier in kept):
            kept.append(word)
    return kept
