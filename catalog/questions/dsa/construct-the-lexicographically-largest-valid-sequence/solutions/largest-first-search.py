def construct_distanced_sequence(n: int) -> list[int]:
    size = 2 * n - 1
    seq = [0] * size
    used = [False] * (n + 1)

    def place(pos: int) -> bool:
        # Fill from pos onward; True once every position is filled.
        if pos == size:
            return True
        if seq[pos]:
            return place(pos + 1)
        for v in range(n, 0, -1):
            if used[v]:
                continue
            if v == 1:
                seq[pos] = 1
                used[1] = True
                if place(pos + 1):
                    return True
                seq[pos] = 0
                used[1] = False
            else:
                second = pos + v
                if second < size and seq[second] == 0:
                    seq[pos] = seq[second] = v
                    used[v] = True
                    if place(pos + 1):
                        return True
                    seq[pos] = seq[second] = 0
                    used[v] = False
        return False

    place(0)
    return seq
