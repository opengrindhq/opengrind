def count_segments(s: str) -> int:
    parts = s.split(' ')
    count = 0
    for part in parts:
        if part != '':  # spaces side by side or at an end leave empty parts
            count += 1
    return count
