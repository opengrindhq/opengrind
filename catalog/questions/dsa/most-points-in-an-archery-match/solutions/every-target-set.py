def maximum_bob_points(num_arrows: int, alice_arrows: list[int]) -> list[int]:
    best_points = -1
    best_mask = 0
    for mask in range(1 << 12):
        arrows = 0
        points = 0
        for section in range(12):
            if (mask >> section) & 1:
                # Winning a target takes one more arrow than Alice put there.
                arrows += alice_arrows[section] + 1
                points += section
        if arrows <= num_arrows and points > best_points:
            best_points = points
            best_mask = mask
    bob = [0] * 12
    arrows = 0
    for section in range(12):
        if (best_mask >> section) & 1:
            bob[section] = alice_arrows[section] + 1
            arrows += bob[section]
    # Spare arrows go to target 0, which is worth no points.
    bob[0] += num_arrows - arrows
    return bob
