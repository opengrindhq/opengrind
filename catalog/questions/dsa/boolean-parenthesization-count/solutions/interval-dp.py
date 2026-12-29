def count_true(exp: str) -> int:
    MOD = 1000000007
    n = (len(exp) + 1) // 2  # number of operands
    # true_ways[i][j]: groupings of operands i through j that are true. false_ways: those that are false.
    true_ways = [[0] * n for _ in range(n)]
    false_ways = [[0] * n for _ in range(n)]
    for i in range(n):
        if exp[2 * i] == "T":
            true_ways[i][i] = 1
        else:
            false_ways[i][i] = 1
    for span in range(2, n + 1):
        for i in range(n - span + 1):
            j = i + span - 1
            for k in range(i, j):
                # The operator after operand k is evaluated last.
                left_true = true_ways[i][k]
                left_false = false_ways[i][k]
                right_true = true_ways[k + 1][j]
                right_false = false_ways[k + 1][j]
                both = left_true * right_true
                only_left = left_true * right_false
                only_right = left_false * right_true
                neither = left_false * right_false
                op = exp[2 * k + 1]
                if op == "&":
                    made_true = both
                    made_false = only_left + only_right + neither
                elif op == "|":
                    made_true = both + only_left + only_right
                    made_false = neither
                else:
                    made_true = only_left + only_right
                    made_false = both + neither
                true_ways[i][j] = (true_ways[i][j] + made_true) % MOD
                false_ways[i][j] = (false_ways[i][j] + made_false) % MOD
    return true_ways[0][n - 1]
