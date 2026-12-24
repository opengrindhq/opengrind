def can_reach(arr: list[int], start: int) -> bool:
    n = len(arr)
    seen = [False] * n
    seen[start] = True
    frontier = [start]
    while frontier:
        i = frontier.pop()
        right = i + arr[i]
        left = i - arr[i]
        if arr[i] == 0:
            return True
        for j in (right, left):
            if 0 <= j < n and not seen[j]:
                seen[j] = True
                frontier.append(j)
    return False
