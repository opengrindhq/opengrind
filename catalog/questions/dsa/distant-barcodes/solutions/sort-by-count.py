from collections import Counter


def rearrange_barcodes(barcodes):
    count = Counter(barcodes)
    # Most common first, so the most common barcode takes the even positions.
    order = sorted(count, key=lambda v: (-count[v], v))
    row = [v for v in order for _ in range(count[v])]
    half = (len(row) + 1) // 2
    result = [0] * len(row)
    result[0::2] = row[:half]
    result[1::2] = row[half:]
    return result
