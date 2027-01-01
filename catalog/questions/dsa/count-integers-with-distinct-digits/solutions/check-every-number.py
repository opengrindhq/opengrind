def count_distinct_digit_numbers(n: int) -> int:
    count = 0
    for x in range(1, n + 1):
        text = str(x)
        distinct = len(set(text)) == len(text)
        if distinct:
            count += 1
    return count
