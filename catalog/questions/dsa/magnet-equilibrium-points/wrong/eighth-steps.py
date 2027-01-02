def magnet_equilibria(positions: list[int]) -> list[float]:
    # Wrong on purpose: eight steps across a gap are far too coarse, and the point where the sides change over is overshot.
    result = []
    pushes = ["?"] * len(positions)
    for i in range(len(positions) - 1):
        start, end = positions[i], positions[i + 1]
        before = float(start)
        for step in range(1, 8):
            x = start + (end - start) * step / 8
            pushes = [round(1 / abs(x - p), 2) for p in positions]
            left = round(sum(pushes[:i + 1]), 2)
            right = round(sum(pushes[i + 1:]), 2)
            if left <= right:
                break
            before = x
        result.append(x)
    return result
