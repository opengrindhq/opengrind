def stone_pile_result(alice_values: list[int], bob_values: list[int]) -> int:
    # Wrong on purpose: each player takes the remaining stone that is worth the most to them.
    remaining = set(range(len(alice_values)))
    difference = 0
    alice_to_move = True
    while remaining:
        if alice_to_move:
            i = max(remaining, key=lambda k: (alice_values[k], -k))
            difference += alice_values[i]
        else:
            i = max(remaining, key=lambda k: (bob_values[k], -k))
            difference -= bob_values[i]
        remaining.remove(i)
        alice_to_move = not alice_to_move
    return (difference > 0) - (difference < 0)
