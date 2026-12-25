def count_segments(s: str) -> int:
    count = 0
    previous_is_space = True  # as if a space stood before the string
    for ch in s:
        if ch != ' ' and previous_is_space:
            count += 1
        previous_is_space = ch == ' '
    return count
