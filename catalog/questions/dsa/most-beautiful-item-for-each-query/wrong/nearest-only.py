from bisect import bisect_right


def maximum_beauty(items: list[list[int]], queries: list[int]) -> list[int]:
    # Wrong on purpose: reads only the most expensive affordable item.
    items = sorted(items)
    prices = [price for price, _ in items]
    answer = []
    for budget in queries:
        count = bisect_right(prices, budget)
        answer.append(items[count - 1][1] if count else 0)
    return answer
