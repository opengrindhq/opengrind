def split_teams_equally(numbers: list[int]) -> list[bool]:
    # Wrong on purpose: any even number is assumed to have two groups of the same size.
    return [n % 2 == 0 for n in numbers]
