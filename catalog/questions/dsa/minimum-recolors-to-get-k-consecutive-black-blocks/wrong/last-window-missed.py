def minimum_recolors(blocks: str, k: int) -> int:
    # Wrong on purpose: the loop stops one start early, so the last window is never checked.
    best = k
    for start in range(len(blocks) - k):
        whites = blocks[start:start + k].count("W")
        best = min(best, whites)
    return best
