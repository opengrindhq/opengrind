def gap_list(word: str) -> tuple[int, ...]:
    places = [ord(letter) - ord("a") for letter in word]
    gaps = []
    for i in range(len(places) - 1):
        gaps.append(places[i + 1] - places[i])
    key = tuple(gaps)  # a list can't be a dictionary key, a tuple can
    return key


def odd_string(words: list[str]) -> str:
    lists = []
    counts: dict[tuple[int, ...], int] = {}
    for word in words:
        gaps = gap_list(word)
        lists.append(gaps)
        counts[gaps] = counts.get(gaps, 0) + 1
    for i in range(len(words)):
        count = counts[lists[i]]
        if count == 1:
            return words[i]
    return ""
