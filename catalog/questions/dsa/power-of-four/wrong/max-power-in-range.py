def is_power_of_four(n: int) -> bool:
    # Wrong on purpose: the list of powers of four stops before four to the fifteenth.
    powers = []
    p = 1
    for _ in range(15):
        powers.append(p)
        p *= 4
    return n in powers
