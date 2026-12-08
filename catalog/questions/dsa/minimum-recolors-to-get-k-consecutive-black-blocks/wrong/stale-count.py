def minimum_recolors(blocks: str, k: int) -> int:
    # Wrong on purpose: slides the window but never takes away the block that leaves it.
    whites = blocks[:k].count("W")
    best = whites
    for i in range(k, len(blocks)):
        if blocks[i] == "W":
            whites += 1
        best = min(best, whites)
    return best
