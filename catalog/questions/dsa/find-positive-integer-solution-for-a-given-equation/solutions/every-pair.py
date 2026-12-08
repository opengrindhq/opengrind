def find_solution(fn, z):
    return [[x, y] for x in range(1, 1001) for y in range(1, 1001) if fn.f(x, y) == z]
