def fizz_buzz(n):
    answer = []
    for i in range(1, n + 1):
        rest3 = i % 3
        rest5 = i % 5
        label = ""
        if rest3 == 0:
            label += "Fizz"
        if rest5 == 0:
            label += "Buzz"
        answer.append(label or str(i))
    return answer
