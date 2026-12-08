def smallest_chair(times: list[list[int]], target_friend: int) -> int:
    order = sorted(range(len(times)), key=lambda i: times[i][0])
    leaves_at = []  # leaves_at[c] is when the friend now on chair c leaves
    for i in order:
        arrive, leave = times[i]
        chair = 0
        while chair < len(leaves_at) and leaves_at[chair] > arrive:
            chair += 1
        if chair == len(leaves_at):
            leaves_at.append(leave)
        else:
            leaves_at[chair] = leave
        if i == target_friend:
            return chair
    return -1
