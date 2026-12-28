def can_alice_win(n: int) -> bool:
    if n == 1:
        return False
    # value[k] is the game value of an order k tree hanging from its parent. An empty tree has value 0.
    value = [0, 1]
    for k in range(2, n):
        left, right = value[k - 2], value[k - 1]
        balance = left ^ right
        value.append(1 + balance)
    # The top node of the whole tree is never worth deleting, so only its two sides count.
    left, right = value[n - 2], value[n - 1]
    balance = left ^ right
    alice_wins = balance != 0
    return alice_wins
