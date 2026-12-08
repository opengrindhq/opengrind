def max_corners(rng):
    return {'x1': 10**9, 'y1': -10**9, 'x2': -10**9, 'y2': 10**9, 'x3': 10**9, 'y3': 10**9}

def random_limits(rng):
    return {'x1': rng.int(-10**9, 10**9), 'y1': rng.int(-10**9, 10**9), 'x2': rng.int(-10**9, 10**9), 'y2': rng.int(-10**9, 10**9), 'x3': rng.int(-10**9, 10**9), 'y3': rng.int(-10**9, 10**9)}

def min_corner(rng):
    return {'x1': -10**9, 'y1': -10**9, 'x2': 10**9, 'y2': -10**9, 'x3': -10**9, 'y3': 10**9}
