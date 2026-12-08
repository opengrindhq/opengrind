def find_root(encoded: list[int]) -> int:
    total = 0
    i = 0
    while i < len(encoded):
        total += encoded[i]
        count = encoded[i + 1]
        # Each child reference cancels one node value; the root's value is never cancelled.
        for j in range(i + 2, i + 2 + count):
            total -= encoded[j]
        i += 2 + count
    return total
