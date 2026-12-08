def maximize_square_area(m, n, h_fences, v_fences):
    H = [1, m] + h_fences
    V = [1, n] + v_fences
    best = -1
    for a in H:
        for b in H:
            if b <= a:
                continue
            side = b - a
            if side <= best:
                continue
            for c in V:
                if any(d - c == side for d in V if d > c):
                    best = side
                    break
    return -1 if best < 0 else best * best % 1_000_000_007
