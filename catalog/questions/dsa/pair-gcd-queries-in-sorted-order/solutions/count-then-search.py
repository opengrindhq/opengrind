from bisect import bisect_right


def gcd_values(nums: list[int], queries: list[int]) -> list[int]:
    top = max(nums)
    count = [0] * (top + 1)
    for x in nums:
        count[x] += 1
    # exact[g]: how many pairs of positions have a gcd of exactly g
    exact = [0] * (top + 1)
    for g in range(top, 0, -1):
        together = sum(count[m] for m in range(g, top + 1, g))
        exact[g] = together * (together - 1) // 2
        for m in range(2 * g, top + 1, g):
            exact[g] -= exact[m]
    # running[g]: how many pairs have a gcd of at most g
    running = [0] * (top + 1)
    for g in range(1, top + 1):
        running[g] = running[g - 1] + exact[g]
    return [bisect_right(running, q) for q in queries]
