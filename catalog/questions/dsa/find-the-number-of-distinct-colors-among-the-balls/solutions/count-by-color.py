def query_results(limit, queries):
    color_of = {}  # ball -> the color it wears now
    balls_wearing = {}  # color -> how many balls wear it now
    result = []
    for ball, color in queries:
        old = color_of.get(ball)
        if old is not None:
            balls_wearing[old] -= 1
            if balls_wearing[old] == 0:
                del balls_wearing[old]
        color_of[ball] = color
        balls_wearing[color] = balls_wearing.get(color, 0) + 1
        result.append(len(balls_wearing))
    return result
