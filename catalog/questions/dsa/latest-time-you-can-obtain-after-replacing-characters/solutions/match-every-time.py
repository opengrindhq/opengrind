def find_latest_time(s: str) -> str:
    for minutes in range(11 * 60 + 59, -1, -1):
        candidate = "%02d:%02d" % (minutes // 60, minutes % 60)
        if all(pattern == "?" or pattern == digit for pattern, digit in zip(s, candidate)):
            return candidate
    return ""
