def winner_of_game(colors: str) -> bool:
    # Wrong on purpose: the row is treated as a ring, so the end pieces get neighbours from the other end.
    n = len(colors)
    alice_moves = 0
    bob_moves = 0
    for i in range(n):
        triple = colors[i - 1] + colors[i] + colors[(i + 1) % n]
        if triple == "AAA":
            alice_moves += 1
        elif triple == "BBB":
            bob_moves += 1
    return alice_moves > bob_moves
