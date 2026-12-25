def find_lucky(arr: list[int]) -> int:
    # Wrong on purpose: a value is called lucky when it has at least as many copies as its own value.
    freq: dict[int, int] = {}
    for x in arr:
        count = freq.get(x, 0) + 1
        freq[x] = count
    return max((value for value, count in freq.items() if count >= value), default=-1)
