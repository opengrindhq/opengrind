def hottest_cities(names: list[str], temps: list[int], k: int) -> list[str]:
    order = sorted(range(len(temps)), key=lambda i: temps[i], reverse=True)
    return [names[i] for i in order[:k]]
