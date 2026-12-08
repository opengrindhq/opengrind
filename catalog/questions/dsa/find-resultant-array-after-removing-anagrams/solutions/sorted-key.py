def remove_anagrams(words: list[str]) -> list[str]:
    result = [words[0]]
    last_key = "".join(sorted(words[0]))
    for word in words[1:]:
        key = "".join(sorted(word))
        if key != last_key:
            result.append(word)
            last_key = key
    return result
