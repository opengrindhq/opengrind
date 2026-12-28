def station_at_minutes(dwell: list[int], queries: list[int]) -> list[int]:
    n = len(dwell)
    stations = list(range(1, n + 1)) + list(range(n, 0, -1))  # the stops of one loop: out, then back
    waits = dwell + dwell[::-1]
    loop = sum(waits)
    answers = []
    for q in queries:
        t = q % loop  # the minute within its loop
        left = t
        k = 0
        while left >= waits[k]:  # stop k is over before minute t
            left -= waits[k]
            k += 1
        answers.append(stations[k])
    return answers
