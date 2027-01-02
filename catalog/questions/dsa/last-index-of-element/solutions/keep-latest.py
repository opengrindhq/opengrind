def last_index(arr: list[int], x: int) -> int:
    latest = -1  # the latest match so far; -1 means none yet
    for i in range(len(arr)):
        if arr[i] == x:
            latest = i  # later than any match before it
    return latest
