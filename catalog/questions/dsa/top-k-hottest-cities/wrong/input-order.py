def hottest_cities(names: list[str], temps: list[int], k: int) -> list[str]:
    # Wrong on purpose: the right k cities, but in input order rather than hottest first.
    order = sorted(range(len(temps)), key=lambda i: temps[i], reverse=True)
    top = order[:k]
    kept = sorted(top)
    result = []
    for city in kept:
        result.append(names[city])
    return result
