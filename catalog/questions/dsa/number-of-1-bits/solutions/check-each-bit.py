def hamming_weight(n: int) -> int:
    count = 0
    for position in range(31):
        count += (n >> position) & 1
    return count
