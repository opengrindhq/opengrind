def solve_missing(equations: list[str]) -> list[int]:
    answers = []
    for eq in equations:
        left, right = eq.split('=')
        a, b = left.split('+')
        total = int(right)
        if a == 'x':
            answers.append(total - int(b))
        else:
            answers.append(total - int(a))
    return answers
