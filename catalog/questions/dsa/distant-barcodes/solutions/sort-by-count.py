from collections import Counter


def rearrange_barcodes(barcodes):
    count = Counter(barcodes)
    # Most common first, ties by value.
    order = sorted(count, key=lambda v: (-count[v], v))
    copies = [count[v] for v in order]
    row = [v for v, c in zip(order, copies) for _ in range(c)]
    n = len(row)
    half = (n + 1) // 2  # how many even positions there are
    result = [0] * n
    for i in range(half):
        slot = 2 * i
        result[slot] = row[i]
    for i in range(half, n):
        left = i - half  # row[left] and row[left + 1] are the neighbours
        slot = 2 * left + 1
        result[slot] = row[i]
    return result
