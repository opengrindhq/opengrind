def first_day_been_in_all_rooms(next_visit):
    mod = 10**9 + 7
    n = len(next_visit)
    visits = [0] * n
    room = 0
    day = 0
    while True:
        visits[room] += 1
        count = visits[room]  # today's visit included
        if room == n - 1:
            return day % mod
        if count % 2 == 1:
            room = next_visit[room]
        else:
            room = room + 1
        day += 1
