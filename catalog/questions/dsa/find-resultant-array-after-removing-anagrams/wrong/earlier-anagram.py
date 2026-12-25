def remove_anagrams(words: list[str]) -> list[str]:
    result = []
    for word in words:
        if all(sorted(word) != sorted(earlier) for earlier in result):
            result.append(word)
    return result
