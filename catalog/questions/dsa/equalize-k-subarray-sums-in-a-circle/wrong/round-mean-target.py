from math import gcd


def make_sub_k_sum_equal(arr: list[int], k: int) -> int:
    # Slip: each class is sent to its average, rounded down, instead of its middle value.
    n = len(arr)
    groups = gcd(n, k)
    total = 0
    for start in range(groups):
        values = arr[start::groups]
        average = sum(values) // len(values)
        total += sum(abs(v - average) for v in values)
    return total
