def count_survivors(asteroids: list[int], lefts: list[int], rights: list[int]) -> list[int]:
    out = []
    for l, r in zip(lefts, rights):
        seg = asteroids[l:r + 1]
        while True:
            before = seg[:]
            lost = []  # positions destroyed in this pass, the right one first
            for i in range(len(before) - 1):
                if before[i] > 0 and before[i + 1] < 0:
                    a, b = before[i], -before[i + 1]
                    if a >= b:
                        lost.append(i + 1)
                    if a <= b:
                        lost.append(i)
                    break
            if not lost:
                break
            for j in lost:
                del seg[j]
        out.append(len(seg))
    return out
