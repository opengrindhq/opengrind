def rearrange_barcodes(barcodes):
    # Wrong on purpose: the row is ordered by barcode value, not by how often each one appears.
    row = sorted(barcodes)
    half = (len(row) + 1) // 2
    result = [0] * len(row)
    result[0::2] = row[:half]
    result[1::2] = row[half:]
    return result
