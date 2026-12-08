def can_reach(arr: list[int], start: int) -> bool:
    # Wrong on purpose: checks the right edge of the row only, so a left jump below zero is not rejected.
    n = len(arr)
    seen = [False] * n
    seen[start] = True
    frontier = [start]
    while frontier:
        i = frontier.pop()
        if arr[i] == 0:
            return True
        for j in (i + arr[i], i - arr[i]):
            if j < n and not seen[j]:
                seen[j] = True
                frontier.append(j)
    return False
