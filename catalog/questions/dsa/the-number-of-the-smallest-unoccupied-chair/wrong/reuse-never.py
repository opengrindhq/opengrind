def smallest_chair(times: list[list[int]], target_friend: int) -> int:
    order = sorted(range(len(times)), key=lambda i: times[i][0])
    chair_of = {}
    for chair, i in enumerate(order):
        chair_of[i] = chair
    return chair_of[target_friend]
