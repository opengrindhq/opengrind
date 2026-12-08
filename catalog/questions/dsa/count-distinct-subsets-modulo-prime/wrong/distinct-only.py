def count_distinct_subsets(arr):
    distinct = set(arr)
    return pow(2, len(distinct), 1_000_000_007)
