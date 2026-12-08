def faulty_sensor(sensor1: list[int], sensor2: list[int]) -> int:
    def can_be_faulty(a: list[int], b: list[int]) -> bool:
        n = len(a)
        first = n
        for i in range(n):
            if a[i] != b[i]:
                first = i
                break
        # Smallest t such that a[j] == b[j + 1] for every j from t to n - 2.
        t = n - 1
        while t > 0 and a[t - 1] == b[t]:
            t -= 1
        return t <= first

    one = can_be_faulty(sensor1, sensor2)
    two = can_be_faulty(sensor2, sensor1)
    if one and not two:
        return 1
    if two and not one:
        return 2
    return -1
