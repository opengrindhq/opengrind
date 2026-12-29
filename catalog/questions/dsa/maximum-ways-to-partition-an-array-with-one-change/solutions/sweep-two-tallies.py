from collections import Counter


def ways_to_partition(nums: list[int], k: int) -> int:
    n = len(nums)
    total = sum(nums)
    # before[p] is the sum of the first p elements. Split point p works when before[p] is half the total.
    before = [0] * (n + 1)
    for j in range(n):
        before[j + 1] = before[j] + nums[j]
    ahead = Counter(before[p] for p in range(1, n))  # split points after the element being changed
    behind = Counter()                               # split points before it
    best = sum(1 for p in range(1, n) if 2 * before[p] == total)
    for i in range(n):
        if i > 0:
            ahead[before[i]] -= 1
            behind[before[i]] += 1
        delta = k - nums[i]
        new_total = total + delta
        found_behind = 0
        found_ahead = 0
        # Split points before element i keep their sums, so they need half of the new total as it is.
        if new_total % 2 == 0:
            need_behind = new_total // 2
            found_behind = behind[need_behind]
        # Split points after element i will move by delta. before + delta = (total + delta) / 2 gives this need.
        if (total - delta) % 2 == 0:
            need_ahead = (total - delta) // 2
            found_ahead = ahead[need_ahead]
        ways = found_behind + found_ahead
        best = max(best, ways)
    return best
