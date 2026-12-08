def three_equal_parts(arr: list[int]) -> list[int]:
    n = len(arr)

    def value(lo: int, hi: int) -> int:
        return int("".join(map(str, arr[lo:hi])), 2)

    for i in range(n - 2):
        for j in range(i + 2, n):
            if value(0, i + 1) == value(i + 1, j) == value(j, n):
                return [i, j]
    return [-1, -1]
