def two_city_sched_cost(costs: list[list[int]]) -> int:
    n = len(costs) // 2
    # Start with everyone in city B, and note what moving each candidate to city A would add.
    all_in_b = 0
    extra = []
    for a, b in costs:
        all_in_b += b
        extra.append(a - b)
    # Then make the n cheapest moves.
    cheapest = sorted(extra)
    total = all_in_b
    for i in range(n):
        move = cheapest[i]
        total += move
    return total
