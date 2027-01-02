def largest_of_three(a: int, b: int, c: int) -> int:
    numbers = [a, b, c]
    answer = a
    for i in range(3):
        beaten = False
        for j in range(3):
            if j != i and numbers[j] > numbers[i]:
                beaten = True
                break
        if not beaten:
            answer = numbers[i]
    return answer
