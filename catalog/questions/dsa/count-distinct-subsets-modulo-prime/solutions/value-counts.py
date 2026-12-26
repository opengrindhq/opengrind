def count_distinct_subsets(arr):
    counts = {}
    for x in arr:
        counts[x] = counts.get(x, 0) + 1
    ways = 1
    for c in counts.values():
        options = c + 1
        ways = ways * options % 1_000_000_007
    return ways
