def bag_refill(capacity: int, threshold: int, demands: list[int]) -> list[int]:
    # Wrong on purpose: takes the gifts out before checking, and never puts them back.
    current = capacity
    result = []
    for demand in demands:
        current -= demand
        if current < 0:
            result.append(-1)
            continue
        if current < threshold:
            current = capacity
        result.append(current)
    return result
