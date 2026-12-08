def asteroid_collision(asteroids):
    # Wrong on purpose: each asteroid meets only the survivor just before it, once.
    result = []
    for x in asteroids:
        if result and result[-1] > 0 and x < 0:
            top = result[-1]
            if top == -x:
                result.pop()
                continue
            if top > -x:
                continue
            result.pop()
        result.append(x)
    return result
