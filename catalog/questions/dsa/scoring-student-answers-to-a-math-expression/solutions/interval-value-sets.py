def score_of_students(s, answers):
    nums = [int(c) for c in s[0::2]]
    ops = s[1::2]
    n = len(nums)
    # reach[i][j]: every value the numbers i through j can make under some grouping.
    reach = [[set() for _ in range(n)] for _ in range(n)]
    for i in range(n):
        reach[i][i] = {nums[i]}
    for length in range(2, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            values = set()
            for m in range(i, j):
                # The operator after number m runs last, so each side is already one value.
                op = ops[m]
                left = reach[i][m]
                right = reach[m + 1][j]
                made = set()
                for a in left:
                    for b in right:
                        value = a + b if op == "+" else a * b
                        made.add(value)
                values |= made
            reach[i][j] = values
    # The correct value: finish each product, then add it to the total.
    total = 0
    term = nums[0]
    for k in range(n - 1):
        digit = nums[k + 1]
        if ops[k] == "*":
            term *= digit
        else:
            total += term
            term = digit
    correct = total + term
    any_order = reach[0][n - 1]
    score = 0
    for answer in answers:
        if answer == correct:
            points = 5
        elif answer in any_order:
            points = 2
        else:
            points = 0
        score += points
    return score
