def min_cost(price: list[list[int]]) -> int:
    # Wrong on purpose: always take the ticket to the next station.
    return sum(price[i][i + 1] for i in range(len(price) - 1))
