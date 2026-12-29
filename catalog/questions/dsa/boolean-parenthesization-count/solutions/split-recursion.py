def count_true(exp: str) -> int:
    MOD = 1000000007
    n = (len(exp) + 1) // 2  # number of operands

    # How many groupings of operands i through j are true, and how many are false.
    def ways(i: int, j: int) -> tuple[int, int]:
        if i == j:
            return (1, 0) if exp[2 * i] == "T" else (0, 1)
        true_ways = 0
        false_ways = 0
        for k in range(i, j):
            # The operator after operand k is evaluated last.
            left_true, left_false = ways(i, k)
            right_true, right_false = ways(k + 1, j)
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
            true_ways = (true_ways + made_true) % MOD
            false_ways = (false_ways + made_false) % MOD
        return (true_ways, false_ways)

    answer = ways(0, n - 1)[0]
    return answer
