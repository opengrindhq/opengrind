def can_arrange(arr: list[int], k: int) -> bool:
    n = len(arr)
    used = [False] * n
    for i in range(n):
        partner = -1
        if used[i]:
            continue
        for j in range(i + 1, n):
            if used[j]:
                continue
            total = arr[i] + arr[j]
            if total % k == 0:
                partner = j
                break
        if partner < 0:
            return False
        used[i] = True
        used[partner] = True
    return True
