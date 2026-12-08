def count_valid_thresholds(complexities: list[int], a: int, b: int) -> int:
    # Wrong on purpose: reads the two values beside the boundary without putting them in order.
    return complexities[b] - complexities[b - 1]
