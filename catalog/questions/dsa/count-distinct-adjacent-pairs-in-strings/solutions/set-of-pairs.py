def count_adjacent_pairs(strings: list[str]) -> list[int]:
    out = []
    for s in strings:
        pairs = set()  # a new set for each string
        for i in range(len(s) - 1):
            pair = s[i:i + 2]
            pairs.add(pair)  # a repeat changes nothing
        out.append(len(pairs))
    return out
