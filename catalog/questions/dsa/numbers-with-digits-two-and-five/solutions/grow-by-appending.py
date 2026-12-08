def digits_two_five(limit: int) -> list[int]:
    result = []
    queue = [2, 5]
    i = 0
    while i < len(queue):
        x = queue[i]
        i += 1
        if x >= limit:
            continue
        result.append(x)
        queue.append(x * 10 + 2)
        queue.append(x * 10 + 5)
    return result
