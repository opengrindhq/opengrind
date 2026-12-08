def bag_refill(capacity: int, threshold: int, demands: list[int]) -> list[int]:
    # Wrong on purpose: refills when the count is at or below the threshold.
    current = capacity
    result = []
    for demand in demands:
        if demand > current:
            result.append(-1)
            continue
        current -= demand
        if current <= threshold:
            current = capacity
        result.append(current)
    return result
