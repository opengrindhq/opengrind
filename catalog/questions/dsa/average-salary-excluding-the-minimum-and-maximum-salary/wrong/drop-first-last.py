def average(salary: list[int]) -> float:
    # Wrong on purpose: assumes the lowest and highest salaries sit at the two ends of the list.
    middle = salary[1:-1]
    return sum(middle) / len(middle)
