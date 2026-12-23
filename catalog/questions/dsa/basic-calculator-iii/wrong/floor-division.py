def calculate(s: str) -> int:
    # Wrong on purpose: division rounds down, as Python's // does, instead of toward zero.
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
            value = a // b
        nums.append(value)

    def rank(op: str) -> int:
        return 1 if op in "+-" else 2

    nums: list[int] = []
    ops: list[str] = []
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
