def min_block_copies_to_make_k_periodic(word, k):
    counts = {}
    for i in range(0, len(word), k):
        block = word[i:i + k]
        counts[block] = counts.get(block, 0) + 1
    # Every block except the most common one must be overwritten once, and copying the most common block is always enough.
    return len(word) // k - max(counts.values())
