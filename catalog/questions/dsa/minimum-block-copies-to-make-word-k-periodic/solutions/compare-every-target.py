def min_block_copies_to_make_k_periodic(word, k):
    blocks = [word[i:i + k] for i in range(0, len(word), k)]
    best = len(blocks)
    for target in blocks:
        # One copy for each block that does not hold the target text yet.
        cost = sum(1 for block in blocks if block != target)
        best = min(best, cost)
    return best
