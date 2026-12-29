def check_if_can_break(s1: str, s2: str) -> bool:
    a = sorted(s1)
    b = sorted(s2)
    first_breaks = True
    second_breaks = True
    for i in range(len(a)):
        if a[i] < b[i]:
            first_breaks = False
        if b[i] < a[i]:
            second_breaks = False
    return first_breaks or second_breaks
