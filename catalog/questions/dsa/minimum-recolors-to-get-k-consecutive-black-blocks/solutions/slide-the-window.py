def minimum_recolors(blocks: str, k: int) -> int:
    whites = blocks.count("W", 0, k)  # the first window, counted once
    best = whites
    for i in range(k, len(blocks)):
        entering = blocks[i]
        leaving = blocks[i - k]
        if entering == "W":
            whites += 1
        if leaving == "W":
            whites -= 1
        best = min(best, whites)
    return best
