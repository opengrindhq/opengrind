def nth_ugly_number(n: int) -> int:
    ugly = [1] * n
    # Each pointer is the index of the earliest ugly number whose multiple by that factor is still to come.
    i2 = i3 = i5 = 0
    for k in range(1, n):
        by2, by3, by5 = 2 * ugly[i2], 3 * ugly[i3], 5 * ugly[i5]
        ugly[k] = min(by2, by3, by5)
        # Move every pointer that produced the chosen number, so a tie is not listed twice.
        if ugly[k] == by2:
            i2 += 1
        if ugly[k] == by3:
            i3 += 1
        if ugly[k] == by5:
            i5 += 1
    return ugly[n - 1]
