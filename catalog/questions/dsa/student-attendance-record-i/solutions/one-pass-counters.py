def check_record(s: str) -> bool:
    absences = 0
    late_run = 0
    for day in s:
        if day == "A":
            absences += 1
        if day == "L":
            late_run += 1
            if late_run >= 3:
                return False
        else:
            late_run = 0
    return absences < 2
