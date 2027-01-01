def bag_refill(capacity: int, threshold: int, demands: list[int]) -> list[int]:
    result = []
    for i in range(len(demands)):
        current = capacity
        output = 0
        for j in range(i + 1):
            demand = demands[j]
            if demand > current:
                output = -1
                continue
            left = current - demand
            current = left
            if left < threshold:
                current = capacity
            output = current
        result.append(output)
    return result
