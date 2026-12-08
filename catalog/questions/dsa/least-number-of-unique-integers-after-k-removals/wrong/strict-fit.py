def find_least_num_of_unique_ints(arr, k):
    # Wrong on purpose: a value is cleared only when its copies are strictly fewer than the removals left.
    counts = {}
    for x in arr:
        counts[x] = counts.get(x, 0) + 1
    sizes = sorted(counts.values())
    unique = len(sizes)
    for size in sizes:
        if size >= k:
            break
        k -= size
        unique -= 1
    return unique
