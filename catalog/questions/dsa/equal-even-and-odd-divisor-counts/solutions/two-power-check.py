def split_teams_equally(numbers: list[int]) -> list[bool]:
    result = []
    for n in numbers:
        by_two = n % 2    # 0 when doubling the odd divisors gives divisors of n
        by_four = n % 4   # 0 when doubling them a second time does too
        result.append(by_two == 0 and by_four != 0)
    return result
