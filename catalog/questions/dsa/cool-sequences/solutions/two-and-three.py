def cool_sequence(n: int) -> list[int]:
    if n <= 2:
        return [-1]
    if n == 3:
        return [2, 3, 25]
    picks = [2, 3]
    total = 5
    x = 4
    while len(picks) < n and x <= 60000:
        if x % 2 == 0 or x % 3 == 0:
            picks.append(x)
            total += x
        x += 1
    over = total % 6
    if over == 0:
        return picks
    # left[r] is the first pick after 2 and 3 that leaves r when divided by 6, or 0.
    left = [0] * 6
    for p in picks[2:]:
        if left[p % 6] == 0:
            left[p % 6] = p
    for spare in range(x, 60001):
        if spare % 2 == 0 or spare % 3 == 0:
            grown = total + spare
            need = grown % 6
            old = left[need]
            if old > 0:
                picks[picks.index(old)] = spare
                total = grown - old
                break
    return picks
