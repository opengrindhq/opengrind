def count_even_odd_frequencies(arr: list[int]) -> list[int]:
    # Wrong on purpose: only a value seen once counts as odd; any repeat is treated as even.
    counts = {}
    for v in arr:
        counts[v] = counts.get(v, 0) + 1
    odd = sum(1 for c in counts.values() if c == 1)
    return [odd, len(counts) - odd]
