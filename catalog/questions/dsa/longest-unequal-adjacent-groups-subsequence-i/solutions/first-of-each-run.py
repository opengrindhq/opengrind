def get_longest_subsequence(words: list[str], groups: list[int]) -> list[str]:
    # The first word starts the pick. After that, a word is taken exactly when its group changes from the word before it.
    picked = [words[0]]
    for i in range(1, len(words)):
        previous = groups[i - 1]
        current = groups[i]
        if current != previous:
            picked.append(words[i])
    return picked
