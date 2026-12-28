def door_crossing_times(arrival: list[int], state: list[int]) -> list[int]:
    n = len(arrival)
    ans = [-1] * n  # -1 until the person has crossed
    served = 0
    last_dir = 1
    last_time = -2
    t = 0
    while served < n:
        previous = t - 1
        first = last_dir if last_time == previous else 1  # the direction the door favours
        waiting = [i for i in range(n) if arrival[i] <= t and ans[i] == -1]
        same_way = [i for i in waiting if state[i] == first]
        if waiting:
            person = same_way[0] if same_way else waiting[0]
            ans[person] = t
            served += 1
            last_dir, last_time = state[person], t
        t += 1
    return ans
