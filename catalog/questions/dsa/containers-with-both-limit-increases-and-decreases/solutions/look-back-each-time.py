def count_mixed_containers(container: list[int], timestamp: list[int], limit: list[int]) -> int:
    n = len(container)
    risen = set()
    fallen = set()
    for i in range(n):
        before = -1
        for j in range(n):
            if container[j] == container[i] and timestamp[j] < timestamp[i]:
                if before == -1 or timestamp[j] > timestamp[before]:
                    before = j
        if before != -1:
            if limit[i] > limit[before]:
                risen.add(container[i])
            elif limit[i] < limit[before]:
                fallen.add(container[i])
    both = risen & fallen
    return len(both)
