from bisect import bisect_right


def gcd_values(nums: list[int], queries: list[int]) -> list[int]:
    top = max(nums)
    count = [0] * (top + 1)
    for x in nums:
        count[x] += 1
    # exact[g]: how many pairs of positions have a gcd of exactly g
    exact = [0] * (top + 1)
    for g in range(top, 0, -1):
        together = sum(count[g::g])  # how many numbers are g, 2g, 3g, ...
        pairs = together * (together - 1) // 2
        larger = sum(exact[2 * g::g])  # pairs already counted under 2g, 3g, ...
        exact[g] = pairs - larger
    # running[v]: how many pairs have a gcd of at most v
    running = [0] * (top + 1)
    for v in range(1, top + 1):
        running[v] = running[v - 1] + exact[v]
    answer = []
    for q in queries:
        found = bisect_right(running, q)  # the first v with running[v] > q
        answer.append(found)
    return answer
