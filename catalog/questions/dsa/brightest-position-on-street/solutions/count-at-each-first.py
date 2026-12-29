def brightest_position(positions: list[int], ranges: list[int]) -> int:
    firsts = [p - r for p, r in zip(positions, ranges)]
    lasts = [p + r for p, r in zip(positions, ranges)]
    best = 0
    answer = 0
    for spot in firsts:
        count = 0
        for first, last in zip(firsts, lasts):
            if first <= spot <= last:  # both ends are lit
                count += 1
        if count > best or (count == best and spot < answer):
            best = count
            answer = spot
    return answer
