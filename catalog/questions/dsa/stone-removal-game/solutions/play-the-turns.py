def can_alice_win(n: int) -> bool:
    need = 10
    bob_to_move = False
    while need > 0 and n >= need:
        n -= need
        need -= 1
        bob_to_move = not bob_to_move
    # The player on the turn that cannot be taken is the one who loses.
    return bob_to_move
