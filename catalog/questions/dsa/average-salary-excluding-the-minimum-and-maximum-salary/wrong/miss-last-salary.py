def average(salary: list[int]) -> float:
    # Wrong on purpose: the lowest and highest are looked for only among the salaries before the last one.
    total = sum(salary)
    lowest = min(salary[:-1])
    highest = max(salary[:-1])
    rest = total - lowest - highest
    count = len(salary) - 2
    answer = rest / count
    return answer
