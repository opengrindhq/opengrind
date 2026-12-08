def longest_common_prefix(strs: list[str]) -> str:
    first = strs[0]
    for i in range(len(first)):
        letter = first[i]
        for word in strs:
            if i >= len(word) or word[i] != letter:
                return first[:i]
    return first
