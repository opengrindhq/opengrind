def count_survivors(asteroids: list[int], lefts: list[int], rights: list[int]) -> list[int]:
    # Wrong on purpose: on a tie the right-mover is removed but the left-mover is kept.
    out = []
    for l, r in zip(lefts, rights):
        stack = []
        for x in asteroids[l:r + 1]:
            alive = True
            while alive and x < 0 and stack and stack[-1] > 0:
                top = stack[-1]
                if top < -x:
                    stack.pop()
                elif top == -x:
                    stack.pop()
                    break
                else:
                    alive = False
            if alive:
                stack.append(x)
        out.append(len(stack))
    return out
