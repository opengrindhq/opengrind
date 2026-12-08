def first_day_been_in_all_rooms(next_visit):
    mod = 10**9 + 7
    n = len(next_visit)
    before = [0] * (n + 1)
    for i in range(n - 1):
        days = (2 + before[i] - before[next_visit[i]]) % mod
        before[i + 1] = (before[i] + days) % mod
    return before[n - 1]
