def count_distinct_subsets(arr):
    n = len(arr)
    count = 0
    for mask in range(1 << n):
        chosen = [arr[i] for i in range(n) if mask >> i & 1]
        if len(set(chosen)) == len(chosen):
            count += 1
    return count % 1_000_000_007
