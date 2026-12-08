from itertools import combinations


def two_city_sched_cost(costs: list[list[int]]) -> int:
    people = len(costs)
    n = people // 2
    best = None
    # Every way to choose the n candidates who fly to city A.
    for to_a in combinations(range(people), n):
        chosen = set(to_a)
        total = sum(costs[i][0] if i in chosen else costs[i][1] for i in range(people))
        if best is None or total < best:
            best = total
    return best
