def average(salary: list[int]) -> float:
    total = 0
    lowest = highest = salary[0]
    for value in salary:
        total += value
        lowest = min(lowest, value)
        highest = max(highest, value)
    rest = total - lowest - highest
    count = len(salary) - 2  # how many salaries are left
    answer = rest / count
    return answer
