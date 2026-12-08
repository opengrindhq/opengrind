def count_segments(s: str) -> int:
    return sum(1 for part in s.split(' ') if part)
