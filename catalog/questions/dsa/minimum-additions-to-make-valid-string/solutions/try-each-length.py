from itertools import count


def add_minimum(word: str) -> int:
    for blocks in count(1):
        text = "abc" * blocks
        spots = []  # where each letter of the word lands in text
        for i, letter in enumerate(text):
            if len(spots) < len(word) and letter == word[len(spots)]:
                spots.append(i)
        if len(spots) == len(word):
            added = len(text) - len(word)
            return added
