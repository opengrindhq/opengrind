def calculate(s: str) -> int:
    def apply(nums: list[int], op: str) -> None:
        b = nums.pop()
        a = nums.pop()
        if op == "+":
            value = a + b
        elif op == "-":
            value = a - b
        elif op == "*":
            value = a * b
        else:
            # Truncate toward zero: take the size of the quotient, then restore the sign.
            q = abs(a) // abs(b)
            value = q if (a < 0) == (b < 0) else -q
        nums.append(value)

    def rank(op: str) -> int:
        return 1 if op in "+-" else 2

    nums: list[int] = []  # numbers waiting for an operator, the newest last
    ops: list[str] = []  # operators and open brackets still waiting, the newest last
    i, n = 0, len(s)
    while i < n:
        c = s[i]
        if c.isdigit():
            j = i + 1
            while j < n and s[j].isdigit():
                j += 1
            v = int(s[i:j])
            nums.append(v)
            i = j
            continue
        if c == "(":
            ops.append(c)
        elif c == ")":
            while ops[-1] != "(":
                apply(nums, ops.pop())
            ops.pop()
        else:
            while ops and ops[-1] != "(" and rank(ops[-1]) >= rank(c):
                apply(nums, ops.pop())
            ops.append(c)
        i += 1
    while ops:
        apply(nums, ops.pop())
    return nums[0]
