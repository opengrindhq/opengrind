def faulty_sensor(sensor1: list[int], sensor2: list[int]) -> int:
    def can_be_faulty(a: list[int], b: list[int]) -> bool:
        # a's last reading can be anything, so only the first m are compared.
        m = len(a) - 1
        for k in range(m + 1):
            # Drop b[k] and compare what is left with a.
            x = 0
            while x < m:
                kept = b[x] if x < k else b[x + 1]
                if a[x] != kept:
                    break
                x += 1
            works = x == m
            if works:
                return True
        return False

    one = can_be_faulty(sensor1, sensor2)
    two = can_be_faulty(sensor2, sensor1)
    if one and not two:
        return 1
    if two and not one:
        return 2
    return -1
