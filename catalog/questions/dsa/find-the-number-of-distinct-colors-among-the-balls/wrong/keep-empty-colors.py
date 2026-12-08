def query_results(limit, queries):
    # Wrong on purpose: when a color loses its last ball, its count drops to zero but the entry stays.
    color_of = {}
    balls_wearing = {}
    result = []
    for ball, color in queries:
        old = color_of.get(ball)
        if old is not None:
            balls_wearing[old] -= 1
        color_of[ball] = color
        balls_wearing[color] = balls_wearing.get(color, 0) + 1
        result.append(len(balls_wearing))
    return result
