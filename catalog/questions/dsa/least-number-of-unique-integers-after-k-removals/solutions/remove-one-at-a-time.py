def find_least_num_of_unique_ints(arr, k):
    counts = {}
    for x in arr:
        counts[x] = counts.get(x, 0) + 1
    for _ in range(k):
        cheapest = min(counts, key=counts.get)
        left = counts[cheapest] - 1
        counts[cheapest] = left
        if left == 0:
            del counts[cheapest]
    return len(counts)
