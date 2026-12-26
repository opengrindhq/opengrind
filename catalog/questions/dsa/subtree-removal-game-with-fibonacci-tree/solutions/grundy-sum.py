def can_alice_win(n: int) -> bool:
    if n == 1:
        return False
    # value[k] is the game value of an order k tree hanging from its parent. An empty tree has value 0.
    value = [0, 1]
    for k in range(2, n):
        value.append(1 + (value[k - 2] ^ value[k - 1]))
    return (value[n - 2] ^ value[n - 1]) != 0
