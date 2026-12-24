def get_permutation(n: int, k: int) -> str:
    # Wrong on purpose: lists arrangements by swapping digits in place, which does not keep them in sorted order.
    found = []
    visit(list(range(1, n + 1)), 0, found)
    return found[k - 1]


def visit(digits, start, made):
    if start == len(digits):
        made.append("".join(map(str, digits)))
        return
    for j in range(start, len(digits)):
        digits[start], digits[j] = digits[j], digits[start]
        visit(digits, start + 1, made)
        digits[start], digits[j] = digits[j], digits[start]
