def count_seniors(details: list[str]) -> int:
    # Wrong on purpose: counts a passenger aged exactly 60.
    count = 0
    for d in details:
        if int(d[11:13]) >= 60:
            count += 1
    return count
