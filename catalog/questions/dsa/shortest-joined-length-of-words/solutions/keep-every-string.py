def join(x: str, y: str) -> str:
    # The two touching letters become one when they match.
    return x + y[1:] if x[-1] == y[0] else x + y


def minimize_concatenated_length(words: list[str]) -> int:
    strings = [words[0]]
    for word in words[1:]:
        grown = []
        for s in strings:
            grown.append(join(s, word))  # the word goes on the right
            grown.append(join(word, s))  # the word goes on the left
        strings = grown
    return min(len(s) for s in strings)
