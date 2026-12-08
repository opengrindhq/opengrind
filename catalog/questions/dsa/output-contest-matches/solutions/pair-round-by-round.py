def contest_bracket(n: int) -> str:
    teams = [str(i) for i in range(1, n + 1)]
    while len(teams) > 1:
        m = len(teams)
        teams = [f'({teams[i]},{teams[m - 1 - i]})' for i in range(m // 2)]
    return teams[0]
