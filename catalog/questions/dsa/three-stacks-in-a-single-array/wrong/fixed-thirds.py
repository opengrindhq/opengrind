def three_stacks(stack: list[int], value: list[int]) -> list[int]:
    # Wrong on purpose: each stack gets a fixed third of the array, and a push onto a full third is dropped.
    n = len(stack)
    cap = n // 3
    base = [0, cap, 2 * cap]
    size = [0, 0, 0]
    arr = [0] * n
    out = []
    for s, v in zip(stack, value):
        if v == -1:
            if size[s] == 0:
                out.append(-1)
            else:
                size[s] -= 1
                out.append(arr[base[s] + size[s]])
        elif size[s] < cap:
            arr[base[s] + size[s]] = v
            size[s] += 1
    return out
