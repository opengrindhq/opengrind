def pancake_sort(arr: list[int]) -> list[int]:
    cur = list(arr)
    flips = []
    # Settle the largest unsettled value first; the values above it are already in their final places.
    for size in range(len(cur), 1, -1):
        i = cur.index(size)
        if i == size - 1:
            continue
        if i > 0:
            # Move the value to the top of the stack.
            cur[: i + 1] = cur[: i + 1][::-1]
            flips.append(i + 1)
        # Now it is on top, so one flip drops it into its own slot.
        cur[:size] = cur[:size][::-1]
        flips.append(size)
    return flips
