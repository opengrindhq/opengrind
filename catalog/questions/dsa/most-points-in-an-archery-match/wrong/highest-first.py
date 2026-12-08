def maximum_bob_points(num_arrows: int, alice_arrows: list[int]) -> list[int]:
    # Wrong on purpose: takes the highest-scoring targets first, as long as the arrows last.
    bob = [0] * 12
    left = num_arrows
    for section in range(11, -1, -1):
        need = alice_arrows[section] + 1
        if need <= left:
            bob[section] = need
            left -= need
    bob[0] += left
    return bob
