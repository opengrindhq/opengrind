def contest_bracket(n: int) -> str:
    units = [str(team) for team in range(1, n + 1)]
    while len(units) > 1:
        m = len(units)
        matches = []
        for i in range(m // 2):
            j = m - 1 - i
            match = f"({units[i]},{units[j]})"
            matches.append(match)
        units = matches
    return units[0]
