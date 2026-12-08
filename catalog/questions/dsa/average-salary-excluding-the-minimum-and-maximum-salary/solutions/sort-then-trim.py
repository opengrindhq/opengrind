def average(salary: list[int]) -> float:
    ordered = sorted(salary)
    middle = ordered[1:-1]
    return sum(middle) / len(middle)
