def find_lucky(arr: list[int]) -> int:
    freq: dict[int, int] = {}
    for x in arr:
        count = freq.get(x, 0) + 1
        freq[x] = count
    best = -1
    for value, count in freq.items():
        if value == count and value > best:
            best = value
    return best
