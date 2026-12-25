def is_additive_number(num: str) -> bool:
    n = len(num)
    for size in range(1, n):
        if 2 * size >= n:
            break
        if num[0] == "0" and size > 1:
            break
        if num[size] == "0" and size > 1:
            continue
        x = int(num[:size])
        y = int(num[size:2 * size])
        pos = 2 * size
        matched = False
        while pos < n:
            total = x + y
            needed = str(total)
            if not num.startswith(needed, pos):
                break
            x, y = y, total
            pos += len(needed)
            matched = True
        if matched and pos == n:
            return True
    return False
