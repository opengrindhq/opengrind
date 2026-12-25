def average(salary: list[int]) -> float:
    ordered = sorted(salary)  # a sorted copy: the lowest is first, the highest is last
    middle = ordered[1:-1]
    rest = 0
    for value in middle:
        rest += value
    count = len(middle)
    answer = rest / count
    return answer
