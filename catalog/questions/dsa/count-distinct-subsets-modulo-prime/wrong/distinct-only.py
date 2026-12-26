def count_distinct_subsets(arr):
    distinct = set()
    for x in arr:
        distinct.add(x)
    ways = pow(2, len(distinct), 1_000_000_007)
    return ways
