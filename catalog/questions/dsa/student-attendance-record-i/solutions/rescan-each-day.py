def check_record(s: str) -> bool:
    for day in range(len(s)):
        if s[:day + 1].count("A") >= 2:
            return False
        if s[max(0, day - 2):day + 1] == "LLL":
            return False
    return True
