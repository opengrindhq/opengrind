def stone_pile_result(alice_values: list[int], bob_values: list[int]) -> int:
    n = len(alice_values)
    swings = []
    for i in range(n):
        up = alice_values[i]  # how the lead moves if Alice takes stone i
        down = -bob_values[i]  # and how it moves if Bob does
        swing = up - down
        swings.append(swing)

    order = sorted(range(n), key=lambda i: -swings[i])
    lead = 0  # Alice's points minus Bob's
    for turn, stone in enumerate(order):
        if turn % 2 == 0:
            lead += alice_values[stone]
        else:
            lead -= bob_values[stone]
    return (lead > 0) - (lead < 0)
