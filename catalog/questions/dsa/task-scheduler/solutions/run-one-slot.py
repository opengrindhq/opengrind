from collections import Counter


def least_interval(tasks: list[str], n: int) -> int:
    counts = Counter(tasks)
    letters = list(counts)
    jobs_left = list(counts.values())
    # The first interval at which each letter may run again.
    free_at = [1] * len(letters)
    remaining = len(tasks)
    slot = 0
    while remaining:
        slot += 1
        pick = -1
        for i, left in enumerate(jobs_left):
            if left and free_at[i] <= slot and (pick < 0 or left > jobs_left[pick]):
                pick = i
        if pick >= 0:
            jobs_left[pick] -= 1
            free_at[pick] = slot + n + 1
            remaining -= 1
    return slot
