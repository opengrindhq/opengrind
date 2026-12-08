def station_at_minutes(dwell: list[int], queries: list[int]) -> list[int]:
    n = len(dwell)
    stations = list(range(1, n + 1)) + list(range(n, 0, -1))
    durations = dwell + dwell[::-1]
    loop = sum(durations)
    answers = []
    for q in queries:
        t = q % loop
        k = 0
        while t >= durations[k]:
            t -= durations[k]
            k += 1
        answers.append(stations[k])
    return answers
