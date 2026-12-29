def completion_times(starts: list[int], durations: list[int]) -> list[int]:
    n = len(starts)
    order = sorted(range(n), key=lambda i: (starts[i], i))
    finish = [0] * n
    free_at = 0  # when the processor can take another task
    for i in order:
        begin = max(free_at, starts[i])  # wait for the processor, or for the task to arrive
        free_at = begin + durations[i]
        finish[i] = free_at
    return finish
