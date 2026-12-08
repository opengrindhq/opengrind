def max_ascent(days: int, up: int, down: int) -> int:
    # Wrong on purpose: pair the days, one ascent and one descent each, and assume the descents match.
    return (days // 2) * up
