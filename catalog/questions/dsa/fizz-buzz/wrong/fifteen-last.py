def fizz_buzz(n):
    # Wrong on purpose: never gives the combined word, so multiples of fifteen get only Fizz.
    answer = []
    for i in range(1, n + 1):
        if i % 3 == 0:
            answer.append("Fizz")
        elif i % 5 == 0:
            answer.append("Buzz")
        else:
            answer.append(str(i))
    return answer
