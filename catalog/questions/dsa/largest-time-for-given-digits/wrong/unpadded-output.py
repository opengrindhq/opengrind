def largest_time_from_digits(arr: list[int]) -> str:
    # Wrong on purpose: the parts are printed as plain numbers, so a small hour or minute loses its leading zero.
    best = ""
    for a in range(4):
        for b in range(4):
            for c in range(4):
                for d in range(4):
                    if len({a, b, c, d}) < 4:
                        continue
                    hour = 10 * arr[a] + arr[b]
                    minute = 10 * arr[c] + arr[d]
                    if hour < 24 and minute < 60:
                        text = f"{hour}:{minute}"
                        if text > best:
                            best = text
    return best
