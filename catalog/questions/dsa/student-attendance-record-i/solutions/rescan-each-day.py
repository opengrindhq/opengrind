def check_record(s: str) -> bool:
    for day in range(len(s)):
        absences = s.count("A", 0, day + 1)
        if absences >= 2:
            return False
        window_start = max(0, day - 2)
        last_three = s[window_start:day + 1]
        if last_three == "LLL":
            return False
    return True
