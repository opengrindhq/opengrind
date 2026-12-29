def completion_times(starts: list[int], durations: list[int]) -> list[int]:
    n = len(starts)
    done = [False] * n
    finish = [0] * n
    free_at = 0  # when the processor can take another task
    for pick in range(n):
        first = -1
        for i in range(n):
            # A strict < keeps the task listed first when two arrive together.
            if not done[i] and (first == -1 or starts[i] < starts[first]):
                first = i
        done[first] = True
        begin = max(free_at, starts[first])
        free_at = begin + durations[first]
        finish[first] = free_at
    return finish
