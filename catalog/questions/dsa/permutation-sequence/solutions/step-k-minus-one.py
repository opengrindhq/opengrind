def get_permutation(n: int, k: int) -> str:
    def next_arrangement(a):
        i = len(a) - 2
        while i >= 0 and a[i] >= a[i + 1]:
            i -= 1
        j = len(a) - 1
        while a[j] <= a[i]:
            j -= 1
        a[i], a[j] = a[j], a[i]
        a[i + 1:] = reversed(a[i + 1:])
        return a

    arrangement = list(range(1, n + 1))
    for _ in range(k - 1):
        arrangement = next_arrangement(arrangement)
    return "".join(map(str, arrangement))
