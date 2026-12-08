def get_longest_subsequence(words: list[str], groups: list[int]) -> list[str]:
    # Wrong on purpose: each word is compared with the first word's group, not with the word picked before it.
    picked = [words[0]]
    for i in range(1, len(words)):
        if groups[i] != groups[0]:
            picked.append(words[i])
    return picked
