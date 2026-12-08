def count_seniors(details: list[str]) -> int:
    # Wrong on purpose: looks only at the tens digit of the age.
    count = 0
    for d in details:
        if int(d[11]) > 6:
            count += 1
    return count
