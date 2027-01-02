def faulty_sensor(sensor1: list[int], sensor2: list[int]) -> int:
    def can_be_faulty(a: list[int], b: list[int]) -> bool:
        n = len(a)
        # The latest place a could have dropped a reading: where the lists first differ.
        first = n
        for i in range(n):
            x, y = a[i], b[i]
            if x != y:
                first = i
                break
        # The earliest place: a[j] == b[j + 1] for every j from t to n - 2.
        t = n - 1
        while t > 0:
            j = t - 1
            p, q = a[j], b[t]
            if p != q:
                break
            t = j
        fits = t <= first
        return fits

    one = can_be_faulty(sensor1, sensor2)
    two = can_be_faulty(sensor2, sensor1)
    if one and not two:
        return 1
    if two and not one:
        return 2
    return -1
