def largest_altitude(gain: list[int]) -> int:
    # Wrong on purpose: the starting point is never compared.
    altitude = 0
    highest = None
    for step in gain:
        altitude += step
        highest = altitude if highest is None else max(highest, altitude)
    return highest
