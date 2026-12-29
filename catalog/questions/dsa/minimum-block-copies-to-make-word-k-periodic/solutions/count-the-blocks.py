def min_block_copies_to_make_k_periodic(word, k):
    counts = {}
    for i in range(0, len(word), k):
        block = word[i:i + k]
        count = counts.get(block, 0) + 1
        counts[block] = count
    # Keep the blocks that hold the most common text. Every other block is overwritten once.
    most = max(counts.values())
    total = len(word) // k
    return total - most
