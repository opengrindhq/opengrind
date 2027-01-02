def split_teams_equally(numbers: list[int]) -> list[bool]:
    # Wrong on purpose: it only rules out multiples of four, so odd numbers pass.
    return [n % 4 != 0 for n in numbers]
