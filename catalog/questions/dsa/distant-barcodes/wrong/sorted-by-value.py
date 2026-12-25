def rearrange_barcodes(barcodes):
    # Wrong on purpose: the row is ordered by barcode value, not by how often each one appears.
    row = sorted(barcodes)
    n = len(row)
    half = (n + 1) // 2
    result = [0] * n
    for i in range(half):
        slot = 2 * i
        result[slot] = row[i]
    for i in range(half, n):
        left = i - half
        slot = 2 * left + 1
        result[slot] = row[i]
    return result
