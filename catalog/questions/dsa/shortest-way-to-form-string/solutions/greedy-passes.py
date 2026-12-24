def shortest_way(source: str, target: str) -> int:
    if set(target) - set(source):
        return -1
    passes = 0
    start = 0  # where the next piece begins in target
    while start < len(target):
        passes += 1
        end = start
        for ch in source:
            if end < len(target) and ch == target[end]:
                end += 1
        start = end
    return passes
