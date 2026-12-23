def max_length(arr: list[str]) -> int:
    best = 0
    n = len(arr)
    for mask in range(1 << n):  # each bit of mask says whether one word is taken
        joined = "".join(arr[i] for i in range(n) if mask >> i & 1)
        letters = set(joined)
        # As many different letters as letters: nothing repeats.
        if len(letters) == len(joined):
            best = max(best, len(joined))
    return best
