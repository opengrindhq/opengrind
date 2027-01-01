def bag_refill(capacity: int, threshold: int, demands: list[int]) -> list[int]:
    # Wrong on purpose: refills when the count is at or below the threshold.
    current = capacity
    result = []
    for demand in demands:
        if demand > current:
            result.append(-1)
            continue
        left = current - demand
        current = left
        if left <= threshold:
            current = capacity
        result.append(current)
    return result
