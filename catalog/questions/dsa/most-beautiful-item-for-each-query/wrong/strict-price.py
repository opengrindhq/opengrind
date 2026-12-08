from bisect import bisect_left


def maximum_beauty(items: list[list[int]], queries: list[int]) -> list[int]:
    # Wrong on purpose: bisect_left stops before any item priced exactly at the budget.
    items = sorted(items)
    prices = [price for price, _ in items]
    best_so_far = []
    top = 0
    for _, beauty in items:
        top = max(top, beauty)
        best_so_far.append(top)
    answer = []
    for budget in queries:
        count = bisect_left(prices, budget)
        answer.append(best_so_far[count - 1] if count else 0)
    return answer
