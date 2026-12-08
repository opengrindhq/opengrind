# Wrong on purpose: sums the n - 1 cheapest roads without checking that they connect the cities.
def minimum_cost(n, edges):
    costs = sorted(road[2] for road in edges)
    return sum(costs[: n - 1])
