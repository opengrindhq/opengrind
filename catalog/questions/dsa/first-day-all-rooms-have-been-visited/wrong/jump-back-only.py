def first_day_been_in_all_rooms(next_visit):
    n = len(next_visit)
    days = [0] * n
    total = 0
    for i in range(n - 1):
        back = next_visit[i]
        days[i] = 2 + (days[back] if back < i else 0)
        total += days[i]
    return total % 1000000007
