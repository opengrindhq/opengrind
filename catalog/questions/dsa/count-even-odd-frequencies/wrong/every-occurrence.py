def count_even_odd_frequencies(arr: list[int]) -> list[int]:
    # Wrong on purpose: adds up occurrences instead of counting distinct values.
    counts = {}
    for v in arr:
        counts[v] = counts.get(v, 0) + 1
    odd = sum(c for c in counts.values() if c % 2 == 1)
    even = sum(c for c in counts.values() if c % 2 == 0)
    return [odd, even]
