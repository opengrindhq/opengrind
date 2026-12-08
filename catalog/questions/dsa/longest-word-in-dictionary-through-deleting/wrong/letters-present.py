def find_longest_word(s: str, dictionary: list[str]) -> str:
    # Wrong on purpose: a word counts when each of its letters appears somewhere in s, in any order.
    best = ""
    for word in dictionary:
        if all(letter in s for letter in word):
            if len(word) > len(best) or (len(word) == len(best) and word < best):
                best = word
    return best
