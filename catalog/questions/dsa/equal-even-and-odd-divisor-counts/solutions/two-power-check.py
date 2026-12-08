def split_teams_equally(numbers: list[int]) -> list[bool]:
    result = []
    for n in numbers:
        result.append(n % 2 == 0 and n % 4 != 0)
    return result
