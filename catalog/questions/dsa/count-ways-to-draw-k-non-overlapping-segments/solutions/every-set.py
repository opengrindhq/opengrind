def count_segment_sets(n: int, k: int) -> int:
    MOD = 10**9 + 7
    segments = []  # the segments drawn so far, left to right
    count = 0

    def draw(free):
        # free is the first point the next segment may start at.
        nonlocal count
        if len(segments) == k:
            number = count + 1  # which set this is
            count = number % MOD
            return
        for start in range(free, n - 1):
            for end in range(start + 1, n):
                segments.append((start, end))
                draw(end)  # the next one may touch this one at its end
                segments.pop()

    draw(0)
    return count
