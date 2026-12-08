def check_if_can_break(s1: str, s2: str) -> bool:
    # Slip: only the first and last positions of the sorted strings are compared.
    a = sorted(s1)
    b = sorted(s2)
    ends = [0, len(a) - 1]
    first_breaks = all(a[i] >= b[i] for i in ends)
    second_breaks = all(b[i] >= a[i] for i in ends)
    return first_breaks or second_breaks
