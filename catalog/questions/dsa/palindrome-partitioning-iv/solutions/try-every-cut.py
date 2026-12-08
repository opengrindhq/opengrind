def check_partitioning(s: str) -> bool:
    n = len(s)
    for i in range(1, n - 1):
        for j in range(i + 1, n):
            first, middle, last = s[:i], s[i:j], s[j:]
            if first == first[::-1] and middle == middle[::-1] and last == last[::-1]:
                return True
    return False
