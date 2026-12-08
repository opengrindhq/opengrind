def max_consecutive(bottom: int, top: int, special: list[int]) -> int:
    # Wrong on purpose: only the gaps between two special floors are measured.
    floors = sorted(special)
    best = 0
    for prev, cur in zip(floors, floors[1:]):
        best = max(best, cur - prev - 1)
    return best
