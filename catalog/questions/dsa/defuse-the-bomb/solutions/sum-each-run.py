def decrypt(code: list[int], k: int) -> list[int]:
    n = len(code)
    result = []
    for i in range(n):
        if k == 0:
            result.append(0)
        elif k > 0:
            result.append(sum(code[(i + j) % n] for j in range(1, k + 1)))
        else:
            result.append(sum(code[(i - j) % n] for j in range(1, -k + 1)))
    return result
