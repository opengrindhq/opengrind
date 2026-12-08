"""Many answers can be longest, so the answer is checked rather than compared. It must be as long as the expected
answer, use words that are in the input, keep them in their original order, and every two neighbouring picks must
come from different groups and differ in exactly one letter of the same length."""


def check(args, expected, actual):
    words, groups = args["words"], args["groups"]
    if not isinstance(actual, list) or len(actual) != len(expected):
        return False
    position = {word: i for i, word in enumerate(words)}
    if any(not isinstance(w, str) or w not in position for w in actual):
        return False
    indices = [position[w] for w in actual]
    for a, b in zip(indices, indices[1:]):
        if b <= a or groups[a] == groups[b] or len(words[a]) != len(words[b]):
            return False
        if sum(x != y for x, y in zip(words[a], words[b])) != 1:
            return False
    return True
