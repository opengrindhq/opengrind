def average(salary: list[int]) -> float:
    # Wrong on purpose: assumes the lowest and highest salaries sit at the two ends of the list.
    middle = salary[1:-1]
    rest = 0
    for value in middle:
        rest += value
    count = len(middle)
    answer = rest / count
    return answer
