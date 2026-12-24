def find_rotate_steps(ring: str, key: str) -> int:
    r = len(ring)
    copies = {}
    for i, ch in enumerate(ring):
        copies.setdefault(ch, []).append(i)

    # Fewest steps to spell key[i:] when dial position at is under the pointer.
    def spell(i: int, at: int) -> int:
        if i == len(key):
            return 0
        letter = key[i]
        best = float("inf")
        for to in copies[letter]:
            gap = abs(at - to)
            turns = min(gap, r - gap)  # the shorter way round
            after = spell(i + 1, to)
            total = turns + 1 + after
            best = min(best, total)
        return best

    fewest = spell(0, 0)
    return fewest
