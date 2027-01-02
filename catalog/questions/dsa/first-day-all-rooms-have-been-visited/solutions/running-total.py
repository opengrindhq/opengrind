def first_day_been_in_all_rooms(next_visit):
    mod = 10**9 + 7
    n = len(next_visit)
    first_day = [0] * n  # the day each room is first visited
    for i in range(n - 1):
        back = next_visit[i]
        # The trip from `back` to `i` took this many days the first time, and takes the same again.
        repeat = (first_day[i] - first_day[back]) % mod
        # One day to go back, the repeated trip, and one day to step on.
        arrive = (first_day[i] + 1 + repeat + 1) % mod
        first_day[i + 1] = arrive
    return first_day[n - 1]
