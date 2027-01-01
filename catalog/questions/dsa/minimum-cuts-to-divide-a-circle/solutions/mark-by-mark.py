def number_of_cuts(n):
    if n == 1:
        return 0
    half_turn = n / 2  # how many marks along the rim lie in half a turn
    reached = [False] * n
    cuts = 0
    for mark in range(n):
        if reached[mark]:
            continue
        cuts += 1
        reached[mark] = True
        far = (mark + half_turn) % n  # where this cut comes out if it runs straight across
        if far == int(far):
            reached[int(far)] = True
    return cuts
