def construct_distanced_sequence(n: int) -> list[int]:
    size = 2 * n - 1
    seq = [0] * size
    used = [False] * (n + 1)
    for pos in range(size):
        if seq[pos]:
            continue
        for v in range(n, 0, -1):
            if used[v]:
                continue
            if v == 1:
                seq[pos] = 1
                used[1] = True
                break
            second = pos + v
            if second < size and seq[second] == 0:
                seq[pos] = seq[second] = v
                used[v] = True
                break
    return seq
