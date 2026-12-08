def find_lucky(arr: list[int]) -> int:
    freq: dict[int, int] = {}
    for x in arr:
        freq[x] = freq.get(x, 0) + 1
    lucky = [v for v, c in freq.items() if v == c]
    return max(lucky, default=-1)
