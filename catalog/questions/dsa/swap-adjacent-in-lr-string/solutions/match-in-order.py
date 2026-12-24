def can_transform(start: str, result: str) -> bool:
    n = len(start)
    i = j = 0
    while True:
        while i < n and start[i] == "X":
            i += 1
        while j < n and result[j] == "X":
            j += 1
        if i == n or j == n:
            return i == n and j == n
        letter = start[i]
        if letter != result[j]:
            return False
        # An L can only move left and an R can only move right.
        if letter == "L" and i < j:
            return False
        if letter == "R" and i > j:
            return False
        i += 1
        j += 1
