def find_least_num_of_unique_ints(arr, k):
    # Wrong on purpose: the most common values are cleared first.
    counts = {}
    for x in arr:
        counts[x] = counts.get(x, 0) + 1
    sizes = sorted(counts.values(), reverse=True)
    unique = len(sizes)
    for size in sizes:
        if size > k:
            break
        k -= size
        unique -= 1
    return unique
