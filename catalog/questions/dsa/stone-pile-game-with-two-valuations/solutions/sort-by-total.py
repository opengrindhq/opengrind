def stone_pile_result(alice_values: list[int], bob_values: list[int]) -> int:
    order = sorted(range(len(alice_values)), key=lambda i: -(alice_values[i] + bob_values[i]))
    difference = 0
    for turn, i in enumerate(order):
        if turn % 2 == 0:
            difference += alice_values[i]
        else:
            difference -= bob_values[i]
    return (difference > 0) - (difference < 0)
