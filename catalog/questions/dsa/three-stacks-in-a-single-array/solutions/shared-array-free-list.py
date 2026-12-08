def three_stacks(stack: list[int], value: list[int]) -> list[int]:
    n = len(stack)
    arr = [0] * n
    # nxt[i] is the slot under slot i in its stack, or the next free slot when i is free.
    nxt = list(range(1, n + 1))
    if n:
        nxt[-1] = -1
    top = [-1, -1, -1]
    free = 0
    out = []
    for s, v in zip(stack, value):
        if v == -1:
            if top[s] == -1:
                out.append(-1)
            else:
                i = top[s]
                out.append(arr[i])
                top[s] = nxt[i]
                nxt[i] = free
                free = i
        else:
            i = free
            free = nxt[i]
            arr[i] = v
            nxt[i] = top[s]
            top[s] = i
    return out
