def find_circle_num(is_connected: list[list[int]]) -> int:
    n = len(is_connected)
    label = list(range(n))
    changed = True
    while changed:
        changed = False
        for i in range(n):
            for j in range(n):
                if is_connected[i][j] and label[j] < label[i]:
                    label[i] = label[j]
                    changed = True
    return len(set(label))
