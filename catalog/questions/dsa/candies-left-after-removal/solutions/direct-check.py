def candies_left(n: int, k: int) -> int:
    if k > n:
        return -1
    return n - k
