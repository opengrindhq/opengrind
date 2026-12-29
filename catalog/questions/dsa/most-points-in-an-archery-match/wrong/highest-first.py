def maximum_bob_points(num_arrows: int, alice_arrows: list[int]) -> list[int]:
    # Wrong on purpose: takes the highest-scoring targets first, as long as the arrows last.
    bob = [0] * 12
    left = num_arrows
    points = 0
    for target in range(11, -1, -1):
        need = alice_arrows[target] + 1
        if need <= left:
            bob[target] = need
            points += target
            left -= need
    bob[0] += left
    return bob
