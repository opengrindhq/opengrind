def can_alice_win(n: int) -> bool:
    need = 10
    bob_to_move = False
    while need > 0 and n >= need:
        n -= need
        need -= 1
        bob_to_move = not bob_to_move
    # When the loop stops, the player whose turn it is can't take it and loses.
    return bob_to_move
