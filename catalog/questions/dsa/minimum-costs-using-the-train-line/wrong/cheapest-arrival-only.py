def min_costs(regular: list[int], express: list[int], express_cost: int) -> list[int]:
    # Wrong on purpose: keeps only the cheapest way to arrive at each stop, and forgets the other route's total.
    total = 0
    riding_express = False
    result = [0]
    for i in range(len(regular)):
        stop = i + 1
        fee = 0 if riding_express else express_cost
        by_regular = total + regular[i]
        by_express = total + fee + express[i]
        riding_express = by_express < by_regular
        total = min(by_regular, by_express)
        result.append(total)
    return result
