def find_longest_word(s: str, dictionary: list[str]) -> str:
    best = ""
    for word in dictionary:
        if len(word) < len(best) or (len(word) == len(best) and word >= best):
            continue
        # Walk s once, matching the word's letters in order.
        i = 0
        for letter in s:
            if i < len(word) and letter == word[i]:
                i += 1
        if i == len(word):
            best = word
    return best
