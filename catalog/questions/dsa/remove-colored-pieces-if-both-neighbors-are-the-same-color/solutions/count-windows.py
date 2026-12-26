def winner_of_game(colors: str) -> bool:
    alice_moves = 0
    bob_moves = 0
    for mid in range(1, len(colors) - 1):
        left = mid - 1
        right = mid + 1
        triple = colors[left:right + 1]
        if triple == "AAA":
            alice_moves += 1
        elif triple == "BBB":
            bob_moves += 1
    # Each removal takes one move from its owner and gives none to the other, so the winner is decided here.
    return alice_moves > bob_moves
