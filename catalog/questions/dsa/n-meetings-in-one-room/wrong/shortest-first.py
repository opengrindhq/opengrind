def max_meetings(starts: list[int], ends: list[int]) -> int:
    # Wrong on purpose: takes the shortest meetings first.
    order = sorted(range(len(starts)), key=lambda i: ends[i] - starts[i])
    count = 0
    taken = []
    for i in order:
        if all(starts[i] > ends[j] or ends[i] <= starts[j] for j in taken):
            taken.append(i)
            count += 1
    return count
