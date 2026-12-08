"""Many picks are right, so the answer is checked rather than compared: it must have the longest length,
use words in their original order, and never put two words from the same group next to each other."""


def check(args, expected, actual):
    words, groups = args["words"], args["groups"]
    if not isinstance(actual, list) or len(actual) != len(expected):
        return False
    position = {word: i for i, word in enumerate(words)}
    last_index, last_group = -1, None
    for word in actual:
        if word not in position:
            return False
        index = position[word]
        if index <= last_index:
            return False
        if last_group is not None and groups[index] == last_group:
            return False
        last_index, last_group = index, groups[index]
    return True
