def largest_time_from_digits(arr: list[int]) -> str:
    # Wrong on purpose: the digits are placed largest first, and that single arrangement is the only one tried.
    d = sorted(arr, reverse=True)
    hour = 10 * d[0] + d[1]
    minute = 10 * d[2] + d[3]
    if hour < 24 and minute < 60:
        return f"{hour:02d}:{minute:02d}"
    return ""
