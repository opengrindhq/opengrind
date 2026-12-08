def average(salary: list[int]) -> float:
    # Wrong on purpose: whole-number division drops any fraction.
    total = sum(salary) - min(salary) - max(salary)
    return total // (len(salary) - 2)
