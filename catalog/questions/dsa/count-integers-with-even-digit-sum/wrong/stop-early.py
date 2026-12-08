def count_even(num: int) -> int:
    # Wrong on purpose: the loop stops one short, so num itself is never checked.
    count = 0
    for x in range(1, num):
        digit_sum = sum(int(d) for d in str(x))
        if digit_sum % 2 == 0:
            count += 1
    return count
