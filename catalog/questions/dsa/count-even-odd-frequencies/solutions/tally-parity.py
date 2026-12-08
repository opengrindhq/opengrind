def count_even_odd_frequencies(arr: list[int]) -> list[int]:
    counts = {}
    for v in arr:
        counts[v] = counts.get(v, 0) + 1
    odd = sum(1 for c in counts.values() if c % 2 == 1)
    return [odd, len(counts) - odd]
