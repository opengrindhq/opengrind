def find_solution(fn, z):
    # Wrong on purpose: returns as soon as one pair matches.
    x, y = 1, 1000
    while x <= 1000 and y >= 1:
        value = fn.f(x, y)
        if value < z:
            x += 1
        elif value > z:
            y -= 1
        else:
            return [[x, y]]
    return []
