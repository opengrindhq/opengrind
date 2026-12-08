def reverse_odd_counts(words: list[str], chars: list[str]) -> list[str]:
    # Wrong on purpose: adds one count per listed character, so a letter listed twice counts twice.
    result = []
    for word in words:
        count = 0
        for c in chars:
            count += word.count(c)
        result.append(word[::-1] if count % 2 else word)
    return result
