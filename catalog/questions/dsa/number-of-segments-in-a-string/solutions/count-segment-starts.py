def count_segments(s: str) -> int:
    count = 0
    previous_is_space = True
    for ch in s:
        if ch != ' ' and previous_is_space:
            count += 1
        previous_is_space = ch == ' '
    return count
