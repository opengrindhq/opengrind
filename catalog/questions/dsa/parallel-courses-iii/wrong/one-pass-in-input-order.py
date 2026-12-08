def minimum_time(n, relations, time):
    finish = list(time)
    for before, course in relations:
        finish[course - 1] = max(finish[course - 1], finish[before - 1] + time[course - 1])
    return max(finish)
