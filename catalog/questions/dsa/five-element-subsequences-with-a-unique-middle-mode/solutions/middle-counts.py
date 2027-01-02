from collections import Counter

MOD = 10**9 + 7


def subsequences_with_middle_mode(nums: list[int]) -> int:
    n = len(nums)
    total = Counter(nums)
    left = {v: 0 for v in total}  # how many of each value stand before position j
    pairs = [k * (k - 1) // 2 for k in range(n + 1)]  # ways to pick two of k things
    equal_left = 0  # pairs of equal numbers on the left side
    equal_right = sum(pairs[c] for c in total.values())  # and on the right side
    answer = 0
    # Fix the middle pick at position j. Two picks come from its left and two from its right.
    for j in range(n):
        middle = nums[j]
        after = n - 1 - j
        same_left = left[middle]
        same_right = total[middle] - same_left - 1
        other_left = j - same_left
        other_right = after - same_right
        equal_right -= same_right  # position j has left the right side

        # Three or more copies of the middle value: the other picks can be anything.
        three = (pairs[same_left] * pairs[other_right] + pairs[other_left] * pairs[same_right]
                 + same_left * other_left * same_right * other_right)
        four = pairs[same_left] * same_right * other_right + same_left * other_left * pairs[same_right]
        more_copies = three + four + pairs[same_left] * pairs[same_right]

        # Exactly two copies: one value v from one side, and two different values, neither of them v, from the other.
        two_copies = 0
        if j >= 2 and after >= 2 and same_left + same_right > 0:
            # Pairs of equal numbers on each side, without the middle value.
            other_equal_left = equal_left - pairs[same_left]
            other_equal_right = equal_right - pairs[same_right]
            different_left = 0
            different_right = 0
            for v in total:
                if v != middle:
                    on_left = left[v]
                    on_right = total[v] - on_left
                    # All pairs without v, less the equal ones.
                    different_right += on_left * (pairs[other_right - on_right] - (other_equal_right - pairs[on_right]))
                    different_left += on_right * (pairs[other_left - on_left] - (other_equal_left - pairs[on_left]))
            two_copies = same_left * different_right + same_right * different_left

        count = more_copies + two_copies
        answer += count
        equal_left += same_left  # position j joins the left side
        left[middle] += 1
    return answer % MOD
