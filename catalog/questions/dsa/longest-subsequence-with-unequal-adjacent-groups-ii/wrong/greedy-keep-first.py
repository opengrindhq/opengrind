def get_words_in_longest_subsequence(words: list[str], groups: list[int]) -> list[str]:
    # Wrong on purpose: the first word is always kept, and each later word is kept only if it fits the last kept word.
    picked = [0]
    for i in range(1, len(words)):
        j = picked[-1]
        if groups[j] != groups[i] and len(words[j]) == len(words[i]):
            if sum(a != b for a, b in zip(words[j], words[i])) == 1:
                picked.append(i)
    return [words[i] for i in picked]
