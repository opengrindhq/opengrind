def gap_list(word: str) -> tuple[int, ...]:
    places = [ord(letter) - ord("a") for letter in word]
    gaps = []
    for i in range(len(places) - 1):
        gaps.append(places[i + 1] - places[i])
    return tuple(gaps)  # a tuple, so it can be compared and used as a table key


def odd_string(words: list[str]) -> str:
    lists = [gap_list(word) for word in words]
    for i in range(len(words)):
        twins = []  # the other words with the same gap list as words[i]
        for j in range(len(words)):
            if j != i and lists[j] == lists[i]:
                twins.append(j)
        if len(twins) == 0:
            return words[i]
    return ""
