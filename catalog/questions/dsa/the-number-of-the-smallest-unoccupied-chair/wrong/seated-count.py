def smallest_chair(times: list[list[int]], target_friend: int) -> int:
    order = sorted(range(len(times)), key=lambda i: times[i][0])
    leaving = []
    for i in order:
        arrive, leave = times[i]
        leaving = [t for t in leaving if t > arrive]
        chair = len(leaving)
        if i == target_friend:
            return chair
        leaving.append(leave)
    return -1
