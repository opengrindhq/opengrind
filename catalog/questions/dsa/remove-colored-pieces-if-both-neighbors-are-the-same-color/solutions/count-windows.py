def winner_of_game(colors: str) -> bool:
    alice_moves = 0
    bob_moves = 0
    for i in range(1, len(colors) - 1):
        triple = colors[i - 1:i + 2]
        if triple == "AAA":
            alice_moves += 1
        elif triple == "BBB":
            bob_moves += 1
    # Each removal takes one move from its owner and gives none to the other, so the winner is decided here.
    return alice_moves > bob_moves
