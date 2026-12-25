def maximum_beauty(items: list[list[int]], queries: list[int]) -> list[int]:
    items = sorted(items)
    n = len(items)
    # best_so_far[i] is the highest beauty among items 0 to i, in price order.
    best_so_far = []
    top = 0
    for i in range(n):
        beauty = items[i][1]
        top = max(top, beauty)
        best_so_far.append(top)
    answer = []
    for budget in queries:
        # Find how many items the budget can buy. The count is always between lo and hi.
        lo, hi = 0, n
        while lo < hi:
            mid = (lo + hi) // 2
            price = items[mid][0]
            if price <= budget:
                lo = mid + 1
            else:
                hi = mid
        answer.append(best_so_far[lo - 1] if lo > 0 else 0)
    return answer
