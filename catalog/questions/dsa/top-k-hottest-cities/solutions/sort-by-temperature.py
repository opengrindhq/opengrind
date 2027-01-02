def hottest_cities(names: list[str], temps: list[int], k: int) -> list[str]:
    # The positions, hottest city first. A position leads to both lists.
    order = sorted(range(len(temps)), key=lambda i: temps[i], reverse=True)
    result = []
    for city in order[:k]:
        result.append(names[city])
    return result
