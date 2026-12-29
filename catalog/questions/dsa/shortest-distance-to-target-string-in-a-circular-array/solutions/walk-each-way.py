def closest_target(words: list[str], target: str, start_index: int) -> int:
    n = len(words)
    best = -1
    for step in (1, -1):
        for moves in range(n):
            at = (start_index + step * moves + n) % n
            if words[at] == target:
                if best == -1 or moves < best:
                    best = moves
                break
    return best
