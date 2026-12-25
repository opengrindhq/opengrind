def find_lucky(arr: list[int]) -> int:
    # Wrong on purpose: any value that repeats is called lucky, whatever its count.
    freq: dict[int, int] = {}
    for x in arr:
        count = freq.get(x, 0) + 1
        freq[x] = count
    return max((value for value, count in freq.items() if count > 1), default=-1)
