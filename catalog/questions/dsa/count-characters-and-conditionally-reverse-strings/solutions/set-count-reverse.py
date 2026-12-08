def reverse_odd_counts(words: list[str], chars: list[str]) -> list[str]:
    wanted = set(chars)
    result = []
    for word in words:
        count = sum(1 for letter in word if letter in wanted)
        result.append(word[::-1] if count % 2 else word)
    return result
