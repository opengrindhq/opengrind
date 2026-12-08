def can_alice_win(n: int) -> bool:
    if n <= 2:
        return False
    # value[k] is the game value of an order k tree hanging from its parent.
    value = [0, 1, 1]
    for k in range(3, n):
        value.append(1 + (value[k - 2] ^ value[k - 1]))
    return (value[n - 2] ^ value[n - 1]) != 0
