def min_swaps(a: list[int], b: list[int]) -> int:
    position = {value: i for i, value in enumerate(a)}
    target = [position[value] for value in b]
    visited = [False] * len(b)
    cycles = 0
    for start in range(len(b)):
        if visited[start]:
            continue
        cycles += 1
        i = start
        while not visited[i]:
            visited[i] = True
            i = target[i]
    return len(b) - cycles
