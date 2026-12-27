def three_equal_parts(arr: list[int]) -> list[int]:
    n = len(arr)

    def value(lo: int, hi: int) -> int:
        # The binary number read from arr[lo] up to, but not including, arr[hi].
        return int("".join(map(str, arr[lo:hi])), 2)

    for i in range(n - 2):
        first = value(0, i + 1)
        for j in range(i + 2, n):
            second = value(i + 1, j)
            third = value(j, n)
            if first == second and second == third:
                return [i, j]
    return [-1, -1]
