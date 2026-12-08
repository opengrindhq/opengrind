def find_lucky(arr: list[int]) -> int:
    # Wrong on purpose: any value that repeats counts as lucky, whatever its count.
    freq: dict[int, int] = {}
    for x in arr:
        freq[x] = freq.get(x, 0) + 1
    return max((v for v, c in freq.items() if c > 1), default=-1)
