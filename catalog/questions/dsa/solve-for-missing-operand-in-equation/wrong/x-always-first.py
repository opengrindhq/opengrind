def solve_missing(equations: list[str]) -> list[int]:
    # Wrong on purpose: assumes x is always the first operand, so the second term is a number.
    answers = []
    for eq in equations:
        left, right = eq.split('=')
        first, second = left.split('+')
        answers.append(int(right) - int(second))
    return answers
