def check_partitioning(s: str) -> bool:
    n = len(s)
    for i in range(1, n - 1):
        for j in range(i + 1, n):
            # Cut before i and before j.
            first, middle, last = s[:i], s[i:j], s[j:]
            first_ok = first == first[::-1]
            middle_ok = first_ok and middle == middle[::-1]
            all_ok = middle_ok and last == last[::-1]
            if all_ok:
                return True
    return False
