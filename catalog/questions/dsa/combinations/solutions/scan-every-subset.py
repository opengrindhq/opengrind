def combine(n, k):
    result = []
    for mask in range(1 << n):
        # The binary digits of mask, read backwards and filled up with zeros:
        # bits[i] is "1" when this subset holds the number i + 1.
        bits = bin(mask)[:1:-1].ljust(n, "0")
        size = bits.count("1")
        if size == k:
            result.append([i + 1 for i in range(n) if bits[i] == "1"])
    return result
