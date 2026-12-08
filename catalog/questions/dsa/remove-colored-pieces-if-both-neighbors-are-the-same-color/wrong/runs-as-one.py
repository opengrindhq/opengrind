def winner_of_game(colors: str) -> bool:
    # Wrong on purpose: each run of three or more pieces counts as one move, however long it is.
    alice_runs = 0
    bob_runs = 0
    i = 0
    n = len(colors)
    while i < n:
        j = i
        while j < n and colors[j] == colors[i]:
            j += 1
        if j - i >= 3:
            if colors[i] == "A":
                alice_runs += 1
            else:
                bob_runs += 1
        i = j
    return alice_runs > bob_runs
