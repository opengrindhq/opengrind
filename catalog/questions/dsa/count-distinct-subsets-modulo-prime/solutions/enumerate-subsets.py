def count_distinct_subsets(arr):
    n = len(arr)
    count = 0
    for mask in range(1 << n):
        # Each bit of mask says whether that position is in the choice.
        chosen = [i for i in range(n) if mask >> i & 1]
        values = [arr[i] for i in chosen]
        if len(set(values)) == len(values):
            count += 1
    return count % 1_000_000_007
