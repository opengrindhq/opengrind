def maximum_time(time: str) -> str:
    for total in range(23 * 60 + 59, -1, -1):
        candidate = f"{total // 60:02d}:{total % 60:02d}"
        clash = -1  # the first place where a given digit differs
        for place in range(5):
            if time[place] != "?" and time[place] != candidate[place]:
                clash = place
                break
        if clash == -1:
            return candidate
    return ""
