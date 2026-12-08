def decrypt(code: list[int], k: int) -> list[int]:
    # Wrong on purpose: treats the list as a line, so a run stops at the ends and misses the wrap.
    n = len(code)
    result = []
    for i in range(n):
        if k > 0:
            result.append(sum(code[i + 1 : min(n, i + 1 + k)]))
        elif k < 0:
            result.append(sum(code[max(0, i + k) : i]))
        else:
            result.append(0)
    return result
