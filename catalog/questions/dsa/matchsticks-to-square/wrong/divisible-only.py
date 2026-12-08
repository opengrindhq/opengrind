def makesquare(matchsticks: list[int]) -> bool:
    # Wrong on purpose: the total must split into four sides and no stick may be longer than a side, nothing more.
    total = sum(matchsticks)
    return total % 4 == 0 and max(matchsticks) <= total // 4
