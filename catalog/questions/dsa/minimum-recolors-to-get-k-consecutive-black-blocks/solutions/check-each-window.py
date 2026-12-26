def minimum_recolors(blocks: str, k: int) -> int:
    best = k
    for start in range(len(blocks) - k + 1):
        whites = blocks.count("W", start, start + k)  # every block of this window, from scratch
        best = min(best, whites)
    return best
