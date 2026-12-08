def contest_bracket(n: int) -> str:
    # Wrong on purpose: each unit meets the one right after it, not the one at the far end.
    teams = [str(i) for i in range(1, n + 1)]
    while len(teams) > 1:
        teams = [f"({teams[i]},{teams[i + 1]})" for i in range(0, len(teams), 2)]
    return teams[0]
