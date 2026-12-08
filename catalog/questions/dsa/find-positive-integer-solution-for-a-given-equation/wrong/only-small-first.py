def find_solution(fn, z):
    # Wrong on purpose: stops walking once x passes y.
    answers = []
    x, y = 1, 1000
    while x <= y and y >= 1:
        value = fn.f(x, y)
        if value < z:
            x += 1
        elif value > z:
            y -= 1
        else:
            answers.append([x, y])
            x += 1
            y -= 1
    return answers
