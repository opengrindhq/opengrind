def reverse_odd_counts(words: list[str], chars: list[str]) -> list[str]:
    wanted = set(chars)
    result = []
    for word in words:
        count = 0
        for letter in word:
            found = letter in wanted
            if found:
                count += 1
        result.append(word[::-1] if count % 2 == 1 else word)
    return result
