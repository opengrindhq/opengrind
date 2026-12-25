def find_kth_number(n: int, k: int) -> int:
    # Step through the dictionary order one number at a time, k - 1 times.
    cur = 1
    for move in range(1, k):
        child = cur * 10
        if child <= n:
            cur = child  # the first longer number that starts with cur
        else:
            if cur >= n:
                cur //= 10  # n itself has no next neighbour, so drop its last digit
            cur += 1
            while cur % 10 == 0:
                cur //= 10  # adding one carried, so drop the zeros it made
    return cur
