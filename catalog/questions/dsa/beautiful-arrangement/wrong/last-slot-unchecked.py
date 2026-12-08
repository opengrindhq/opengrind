def count_arrangement(n):
    # Wrong on purpose: the last position is never checked, so its number is taken without the test.
    used = [False] * (n + 1)

    def place(pos):
        if pos == n:
            return 1
        total = 0
        for v in range(1, n + 1):
            if not used[v] and (v % pos == 0 or pos % v == 0):
                used[v] = True
                total += place(pos + 1)
                used[v] = False
        return total

    return place(1)
