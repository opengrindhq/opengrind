def completion_times(starts: list[int], durations: list[int]) -> list[int]:
    n = len(starts)
    order = sorted(range(n), key=lambda i: (starts[i], i))
    finish = [0] * n
    free_at = 0
    for i in order:
        free_at = max(free_at, starts[i]) + durations[i]
        finish[i] = free_at
    return finish
