def contest_bracket(n: int) -> str:
    # Wrong on purpose: units are sorted as text before pairing, so team 10 comes before team 2.
    teams = [str(i) for i in range(1, n + 1)]
    while len(teams) > 1:
        teams.sort()
        m = len(teams)
        teams = [f'({teams[i]},{teams[m - 1 - i]})' for i in range(m // 2)]
    return teams[0]
