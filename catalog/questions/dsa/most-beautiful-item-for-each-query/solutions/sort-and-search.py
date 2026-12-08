from bisect import bisect_right


def maximum_beauty(items: list[list[int]], queries: list[int]) -> list[int]:
    items = sorted(items)
    prices = [price for price, _ in items]
    best_so_far = []
    top = 0
    for _, beauty in items:
        top = max(top, beauty)
        best_so_far.append(top)
    answer = []
    for budget in queries:
        count = bisect_right(prices, budget)
        answer.append(best_so_far[count - 1] if count else 0)
    return answer
