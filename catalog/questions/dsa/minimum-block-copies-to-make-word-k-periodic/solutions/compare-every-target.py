def min_block_copies_to_make_k_periodic(word, k):
    blocks = [word[i:i + k] for i in range(0, len(word), k)]
    best = len(blocks)
    for target in blocks:
        best = min(best, sum(1 for block in blocks if block != target))
    return best
