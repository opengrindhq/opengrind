def find_longest_word(s: str, dictionary: list[str]) -> str:
    # Wrong on purpose: on a tie in length, keeps the word that came first in the dictionary.
    best = ""
    for word in dictionary:
        if len(word) <= len(best):
            continue
        i = 0
        for letter in s:
            if i < len(word) and letter == word[i]:
                i += 1
        if i == len(word):
            best = word
    return best
