def get_permutation(n: int, k: int) -> str:
    # Wrong on purpose: lists arrangements by swapping digits in place, which does not keep them in sorted order.
    digits = list(range(1, n + 1))
    found = []

    def visit(start):
        if start == n:
            found.append("".join(map(str, digits)))
            return
        for j in range(start, n):
            digits[start], digits[j] = digits[j], digits[start]
            visit(start + 1)
            digits[start], digits[j] = digits[j], digits[start]

    visit(0)
    return found[k - 1]
