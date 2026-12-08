def min_block_copies_to_make_k_periodic(word, k):
    # Wrong on purpose: the first block is taken as the pattern, whatever it looks like.
    blocks = [word[i:i + k] for i in range(0, len(word), k)]
    return sum(1 for block in blocks if block != blocks[0])
