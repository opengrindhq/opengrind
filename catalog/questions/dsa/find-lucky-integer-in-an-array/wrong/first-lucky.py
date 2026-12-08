def find_lucky(arr: list[int]) -> int:
    # Wrong on purpose: returns the first lucky value in the array, not the largest.
    freq: dict[int, int] = {}
    for x in arr:
        freq[x] = freq.get(x, 0) + 1
    for x in arr:
        if freq[x] == x:
            return x
    return -1
