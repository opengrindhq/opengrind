def largest_altitude(gain: list[int]) -> int:
    altitude = 0
    highest = 0
    for step in gain:
        altitude += step
        highest = max(highest, altitude)
    return highest
