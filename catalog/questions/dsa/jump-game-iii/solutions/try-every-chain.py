def can_reach(arr: list[int], start: int) -> bool:
    n = len(arr)

    def follow(i: int, jumps_left: int) -> bool:
        if arr[i] == 0:
            return True
        if jumps_left == 0:
            return False
        for jump in (arr[i], -arr[i]):
            j = i + jump
            if 0 <= j < n and follow(j, jumps_left - 1):
                return True
        return False

    # A shortest chain never stands on a cell twice, so n - 1 jumps are enough.
    return follow(start, n - 1)
