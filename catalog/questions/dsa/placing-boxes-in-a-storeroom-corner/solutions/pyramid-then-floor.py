def minimum_boxes(n: int) -> int:
    # The largest full pile that fits. Each new layer goes underneath, one diagonal wider than the last.
    layers = 0
    bottom = 0  # boxes in the bottom layer
    held = 0  # boxes in the whole pile
    taller = 1  # boxes in a pile one layer taller
    while taller <= n:
        layers += 1
        bottom += layers
        held += bottom
        taller = held + bottom + layers + 1

    # Spots along the pile's edge: the first takes 1 box, the second 2, the third 3.
    left = n - held
    extra = 0
    floor = bottom
    while extra + 1 <= left:
        extra += 1
        left -= extra
        floor += 1

    # Too few boxes to fill the next spot, but they still need it.
    if left > 0:
        floor += 1
    return floor
