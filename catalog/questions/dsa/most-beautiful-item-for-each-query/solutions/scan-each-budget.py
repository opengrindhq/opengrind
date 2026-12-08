def maximum_beauty(items: list[list[int]], queries: list[int]) -> list[int]:
    answer = []
    for budget in queries:
        best = 0
        for price, beauty in items:
            if price <= budget and beauty > best:
                best = beauty
        answer.append(best)
    return answer
