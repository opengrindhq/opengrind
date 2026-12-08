def find_max_form(strs: list[str], m: int, n: int) -> int:
    # Wrong on purpose: the two budgets are merged into one, so only the total length is checked.
    budget = m + n
    count = 0
    for s in sorted(strs, key=len):
        if len(s) <= budget:
            budget -= len(s)
            count += 1
    return count
