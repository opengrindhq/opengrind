def average(salary: list[int]) -> float:
    total = 0
    lowest = highest = salary[0]
    for value in salary:
        total += value
        lowest = min(lowest, value)
        highest = max(highest, value)
    return (total - lowest - highest) / (len(salary) - 2)
