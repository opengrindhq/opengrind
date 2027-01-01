def count_survivors(asteroids: list[int], lefts: list[int], rights: list[int]) -> list[int]:
    out = []
    for k in range(len(lefts)):
        l, r = lefts[k], rights[k]
        stack = []
        for i in range(l, r + 1):
            x = asteroids[i]
            size = abs(x)
            alive = True
            while alive and x < 0 and stack and stack[-1] > 0:
                top = stack[-1]
                if top < size:
                    stack.pop()
                elif top == size:
                    stack.pop()
                    alive = False
                else:
                    alive = False
            if alive:
                stack.append(x)
        out.append(len(stack))
    return out
