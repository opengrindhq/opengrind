def remove_anagrams(words: list[str]) -> list[str]:
    first = words[0]
    result = [first]
    for word in words[1:]:
        if sorted(word) != sorted(first):
            result.append(word)
    return result
