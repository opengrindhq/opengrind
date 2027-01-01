def reverse_odd_counts(words: list[str], chars: list[str]) -> list[str]:
    # Wrong on purpose: counts each different letter once, so a letter that repeats in the word adds only one.
    wanted = set(chars)
    result = []
    for word in words:
        count = len(wanted & set(word))
        result.append(word[::-1] if count % 2 == 1 else word)
    return result
