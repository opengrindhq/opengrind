def average(salary: list[int]) -> float:
    # Wrong on purpose: whole-number division drops any fraction.
    rest = sum(salary) - min(salary) - max(salary)
    count = len(salary) - 2
    answer = rest // count
    return answer
