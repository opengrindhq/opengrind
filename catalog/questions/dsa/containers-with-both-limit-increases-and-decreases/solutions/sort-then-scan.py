def count_mixed_containers(container: list[int], timestamp: list[int], limit: list[int]) -> int:
    order = sorted(range(len(container)), key=lambda i: (container[i], timestamp[i]))
    count = 0
    i = 0
    n = len(order)
    while i < n:
        cid = container[order[i]]
        rose = fell = False
        j = i
        while j < n and container[order[j]] == cid:
            if j > i:
                prev = limit[order[j - 1]]
                cur = limit[order[j]]
                if cur > prev:
                    rose = True
                elif cur < prev:
                    fell = True
            j += 1
        if rose and fell:
            count += 1
        i = j
    return count
