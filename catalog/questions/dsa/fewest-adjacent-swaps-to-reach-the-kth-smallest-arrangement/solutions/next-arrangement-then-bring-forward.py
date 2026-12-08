def get_min_swaps(num: str, k: int) -> int:
    def next_arrangement(a: list[str]) -> None:
        # Rewrite a in place as the next larger arrangement of its digits.
        i = len(a) - 2
        while a[i] >= a[i + 1]:
            i -= 1
        j = len(a) - 1
        while a[j] <= a[i]:
            j -= 1
        a[i], a[j] = a[j], a[i]
        a[i + 1:] = a[i + 1:][::-1]

    target = list(num)
    for _ in range(k):
        next_arrangement(target)

    cur = list(num)
    swaps = 0
    for i in range(len(cur)):
        # The nearest copy of the digit the target needs at position i.
        j = i
        while cur[j] != target[i]:
            j += 1
        while j > i:
            cur[j], cur[j - 1] = cur[j - 1], cur[j]
            j -= 1
            swaps += 1
    return swaps
