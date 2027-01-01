def count_survivors(asteroids: list[int], lefts: list[int], rights: list[int]) -> list[int]:
    # Wrong on purpose: plays out the whole row once, then counts its survivors inside each range.
    stack = []
    for i, x in enumerate(asteroids):
        alive = True
        while alive and x < 0 and stack and asteroids[stack[-1]] > 0:
            top = asteroids[stack[-1]]
            if top <= -x:
                stack.pop()
            if top >= -x:
                alive = False
        if alive:
            stack.append(i)
    return [sum(1 for i in stack if l <= i <= r) for l, r in zip(lefts, rights)]
