def three_stacks(stack: list[int], value: list[int]) -> list[int]:
    n = len(stack)
    arr = [0] * n
    # nxt[slot] is the slot below it in its stack or, when the slot is free, the next free slot.
    nxt = list(range(1, n + 1))
    if n:
        nxt[-1] = -1
    top = [-1, -1, -1]
    free = 0
    out = []
    for i in range(n):
        s = stack[i]
        v = value[i]
        if v == -1:
            if top[s] == -1:
                out.append(-1)
            else:
                slot = top[s]
                out.append(arr[slot])
                top[s] = nxt[slot]
                nxt[slot] = free
                free = slot
        else:
            slot = free
            free = nxt[slot]
            arr[slot] = v
            nxt[slot] = top[s]
            top[s] = slot
    return out
