def faulty_sensor(sensor1: list[int], sensor2: list[int]) -> int:
    # Wrong on purpose: one matching reading after the lists part is taken as proof.
    n = len(sensor1)
    for i in range(n - 1):
        if sensor1[i] != sensor2[i]:
            if sensor1[i] == sensor2[i + 1]:
                return 1
            if sensor2[i] == sensor1[i + 1]:
                return 2
            return -1
    return -1
