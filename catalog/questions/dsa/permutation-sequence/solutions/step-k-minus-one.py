def get_permutation(n: int, k: int) -> str:
    def next_arrangement(a):
        i = len(a) - 2
        while a[i] >= a[i + 1]:  # the rightmost digit with a larger one after it
            i -= 1
        j = len(a) - 1
        while a[j] <= a[i]:  # the smallest larger digit to its right
            j -= 1
        a[i], a[j] = a[j], a[i]
        a[i + 1:] = reversed(a[i + 1:])

    arrangement = list(range(1, n + 1))
    for position in range(2, k + 1):
        next_arrangement(arrangement)
    return "".join(map(str, arrangement))
