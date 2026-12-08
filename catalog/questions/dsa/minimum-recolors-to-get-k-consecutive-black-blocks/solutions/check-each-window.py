def minimum_recolors(blocks: str, k: int) -> int:
    best = k
    for start in range(len(blocks) - k + 1):
        whites = blocks[start:start + k].count("W")
        best = min(best, whites)
    return best
