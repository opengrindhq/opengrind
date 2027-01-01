def gap_list(word: str) -> tuple[int, ...]:
    places = [ord(letter) - ord("a") for letter in word]
    gaps = []
    for i in range(len(places) - 1):
        gaps.append(places[i + 1] - places[i])
    return tuple(gaps)  # a tuple, so it can be compared and used as a table key


def odd_string(words: list[str]) -> str:
    lists = []
    counts: dict[tuple[int, ...], int] = {}
    for word in words:
        gaps = gap_list(word)
        lists.append(gaps)
        counts[gaps] = counts.get(gaps, 0) + 1
    for word, gaps in zip(words, lists):
        if counts[gaps] == 1:
            return word
    return ""
