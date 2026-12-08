def rearrange_barcodes(barcodes):
    # Wrong on purpose: the barcodes are used in the order they were given.
    row = list(barcodes)
    half = (len(row) + 1) // 2
    result = [0] * len(row)
    result[0::2] = row[:half]
    result[1::2] = row[half:]
    return result
