def find_solution(fn, z):
    answers = []
    for x in range(1, 1001):
        low, high = 1, 1000
        while low <= high:
            mid = (low + high) // 2
            value = fn.f(x, mid)
            if value < z:
                low = mid + 1
            elif value > z:
                high = mid - 1
            else:
                answers.append([x, mid])
                break
    return answers
