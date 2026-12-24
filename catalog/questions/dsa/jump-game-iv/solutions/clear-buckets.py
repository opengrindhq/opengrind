def min_jumps(arr: list[int]) -> int:
    last = len(arr) - 1
    by_value = {}
    for at, v in enumerate(arr):
        by_value.setdefault(v, []).append(at)
    seen = [False] * len(arr)
    seen[0] = True
    level = [0]
    steps = 0
    while level:
        following = []
        for i in level:
            if i == last:
                return steps
            for j in (i - 1, i + 1):
                if 0 <= j <= last and not seen[j]:
                    seen[j] = True
                    following.append(j)
            # Taking the group out means each value is expanded once, by the first index that reaches it.
            group = by_value.pop(arr[i], [])
            for j in group:
                if not seen[j]:
                    seen[j] = True
                    following.append(j)
        level = following
        steps += 1
    return -1
