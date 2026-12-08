def faulty_sensor(sensor1: list[int], sensor2: list[int]) -> int:
    # Wrong on purpose: only sensor 1 is checked, and the answer is never -1.
    n = len(sensor1)
    first = n
    for i in range(n):
        if sensor1[i] != sensor2[i]:
            first = i
            break
    t = n - 1
    while t > 0 and sensor1[t - 1] == sensor2[t]:
        t -= 1
    return 1 if t <= first else 2
