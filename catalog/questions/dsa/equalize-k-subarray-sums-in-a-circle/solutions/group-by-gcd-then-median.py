from math import gcd


def make_sub_k_sum_equal(arr: list[int], k: int) -> int:
    n = len(arr)
    # Equal window sums force arr[i] == arr[(i + k) % n], so each class of indices mod gcd(n, k) holds one value.
    groups = gcd(n, k)
    total = 0
    for start in range(groups):
        values = sorted(arr[start::groups])
        middle = values[len(values) // 2]
        cost = 0
        for v in values:
            gap = abs(v - middle)
            cost += gap
        total += cost
    return total
