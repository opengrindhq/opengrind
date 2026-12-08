def count_survivors(asteroids: list[int], lefts: list[int], rights: list[int]) -> list[int]:
    out = []
    for l, r in zip(lefts, rights):
        seg = asteroids[l:r + 1]
        found = True
        while found:
            found = False
            for i in range(len(seg) - 1):
                if seg[i] > 0 and seg[i + 1] < 0:
                    a, b = seg[i], -seg[i + 1]
                    if a > b:
                        del seg[i + 1]
                    elif a < b:
                        del seg[i]
                    else:
                        del seg[i:i + 2]
                    found = True
                    break
        out.append(len(seg))
    return out
