def shortest_way(source: str, target: str) -> int:
    # Wrong on purpose: a walk counts only if it reaches the end of source.
    if set(target) - set(source):
        return -1
    passes = 0
    j = 0
    while j < len(target):
        i = 0
        while i < len(source) and j < len(target):
            if source[i] == target[j]:
                j += 1
            i += 1
        if i == len(source):
            passes += 1
    return passes
