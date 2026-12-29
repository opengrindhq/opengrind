def contest_bracket(n: int) -> str:
    units = [str(team) for team in range(1, n + 1)]
    strongest = list(range(1, n + 1))
    while len(units) > 1:
        m = len(units)
        taken = [False] * m
        matches = []
        leaders = []
        for _ in range(m // 2):
            # Read the whole list for the strongest and the weakest unit not taken yet.
            best = -1
            worst = -1
            for k in range(m):
                if taken[k]:
                    continue
                if best == -1 or strongest[k] < strongest[best]:
                    best = k
                if worst == -1 or strongest[k] > strongest[worst]:
                    worst = k
            taken[best] = True
            taken[worst] = True
            match = f"({units[best]},{units[worst]})"
            matches.append(match)
            leaders.append(strongest[best])
        units = matches
        strongest = leaders
    return units[0]
