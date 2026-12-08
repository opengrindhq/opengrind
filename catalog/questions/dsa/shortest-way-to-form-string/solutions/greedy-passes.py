def shortest_way(source: str, target: str) -> int:
    if set(target) - set(source):
        return -1
    passes = 0
    j = 0
    while j < len(target):
        passes += 1
        for ch in source:
            if j < len(target) and ch == target[j]:
                j += 1
    return passes
