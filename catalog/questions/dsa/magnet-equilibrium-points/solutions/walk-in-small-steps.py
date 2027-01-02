STEPS_PER_UNIT = 1000  # one step is 0.001


def magnet_equilibria(positions: list[int]) -> list[float]:
    result = []
    n = len(positions)
    for i in range(n - 1):
        x = float(positions[i + 1])
        for step in range(1, (positions[i + 1] - positions[i]) * STEPS_PER_UNIT):
            x = positions[i] + step / STEPS_PER_UNIT
            left = sum(1 / (x - p) for p in positions[:i + 1])
            right = sum(1 / (p - x) for p in positions[i + 1:])
            if left <= right:
                break
        # The sides changed over during the last step, so take the middle of it.
        result.append(x - 0.5 / STEPS_PER_UNIT)
    return result
