def count_seniors(details: list[str]) -> int:
    count = 0
    for d in details:
        age = int(d[11:13])
        if age > 60:
            count += 1
    return count
