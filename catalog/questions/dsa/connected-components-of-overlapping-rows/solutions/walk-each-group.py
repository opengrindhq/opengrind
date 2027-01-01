from collections import deque


def number_of_components(properties: list[list[int]], k: int) -> int:
    n = len(properties)
    group_of = [0] * n  # 0 means no walk has reached the row yet
    groups = 0
    for start in range(n):
        if group_of[start] != 0:
            continue
        groups += 1
        group_of[start] = groups
        waiting = deque([start])
        while waiting:
            row = waiting.popleft()
            found = []  # the new rows this row leads to
            for other in range(n):
                if group_of[other] != 0:
                    continue
                shared = []
                for value in properties[row]:
                    # A repeat of a value already in shared counts once.
                    if value in properties[other] and value not in shared:
                        shared.append(value)
                if len(shared) >= k:
                    group_of[other] = groups
                    found.append(other)
            waiting.extend(found)
    return groups
