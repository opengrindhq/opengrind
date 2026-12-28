def find_root(encoded: list[int]) -> int:
    # Wrong on purpose: assume the root is the node with the most children.
    best_value, best_count = 0, -1
    i = 0
    while i < len(encoded):
        value = encoded[i]
        count = encoded[i + 1]
        if count > best_count:
            best_value, best_count = value, count
        i += 2 + count
    return best_value
