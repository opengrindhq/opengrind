def pancake_sort(arr: list[int]) -> list[int]:
    def flip(stack, k):
        return stack[:k][::-1] + stack[k:]

    cur = list(arr)
    flips = []
    # Settle the largest unsettled value first; the values above it are already in their final places.
    for size in range(len(cur), 1, -1):
        i = cur.index(size)
        if i == size - 1:
            continue
        lifted = cur
        if i > 0:
            # Bring the value to the top of the stack.
            lifted = flip(cur, i + 1)
            flips.append(i + 1)
        # Now it is on top, so one flip drops it into its own slot.
        cur = flip(lifted, size)
        flips.append(size)
    return flips
