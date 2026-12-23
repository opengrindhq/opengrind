from itertools import combinations


def two_city_sched_cost(costs: list[list[int]]) -> int:
    people = len(costs)
    n = people // 2
    best = None
    # Every way to choose the n candidates who fly to city A. The others fly to city B.
    for to_a in combinations(range(people), n):
        chosen = set(to_a)
        to_b = [i for i in range(people) if i not in chosen]
        fares_a = sum(costs[i][0] for i in to_a)
        fares_b = sum(costs[i][1] for i in to_b)
        total = fares_a + fares_b
        if best is None or total < best:
            best = total
    return best
