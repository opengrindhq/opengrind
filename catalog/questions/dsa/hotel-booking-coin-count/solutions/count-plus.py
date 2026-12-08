def count_coins(queries: list[str]) -> int:
    return sum(1 for q in queries if q[0] == '+')
