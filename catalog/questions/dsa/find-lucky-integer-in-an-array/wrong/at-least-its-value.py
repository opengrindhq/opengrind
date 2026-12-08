def find_lucky(arr: list[int]) -> int:
    # Wrong on purpose: a value counts as lucky when it appears at least as often as its own value.
    freq: dict[int, int] = {}
    for x in arr:
        freq[x] = freq.get(x, 0) + 1
    return max((v for v, c in freq.items() if c >= v), default=-1)
