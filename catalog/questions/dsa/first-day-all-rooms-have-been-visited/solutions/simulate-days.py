def first_day_been_in_all_rooms(next_visit):
    n = len(next_visit)
    visits = [0] * n
    room = 0
    day = 0
    while True:
        visits[room] += 1
        if room == n - 1 and visits[room] == 1:
            return day % 1000000007
        if visits[room] % 2 == 1:
            room = next_visit[room]
        else:
            room = (room + 1) % n
        day += 1
