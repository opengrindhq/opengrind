def pairs(fn, z):
    return [[x, y] for x in range(1, z + 1) for y in range(1, z + 1) if fn.f(x, y) == z]
