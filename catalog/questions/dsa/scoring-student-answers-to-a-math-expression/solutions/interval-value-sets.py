def score_of_students(s, answers):
    nums = [int(c) for c in s[0::2]]
    ops = s[1::2]
    n = len(nums)
    # reach[i][j]: every value the operands i through j can make under some grouping.
    reach = [[set() for _ in range(n)] for _ in range(n)]
    for i in range(n):
        reach[i][i] = {nums[i]}
    for length in range(2, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            values = set()
            for m in range(i, j):
                left, right = reach[i][m], reach[m + 1][j]
                if ops[m] == "+":
                    values.update(a + b for a in left for b in right)
                else:
                    values.update(a * b for a in left for b in right)
            reach[i][j] = values
    # The rule value: multiplication first, then addition, both left to right.
    total = 0
    term = nums[0]
    for m in range(n - 1):
        if ops[m] == "*":
            term *= nums[m + 1]
        else:
            total += term
            term = nums[m + 1]
    correct = total + term
    any_order = reach[0][n - 1]
    score = 0
    for a in answers:
        if a == correct:
            score += 5
        elif a in any_order:
            score += 2
    return score
