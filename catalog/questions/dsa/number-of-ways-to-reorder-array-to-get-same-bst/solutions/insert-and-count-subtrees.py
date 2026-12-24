from math import comb

MOD = 10**9 + 7


def num_of_ways(nums: list[int]) -> int:
    n = len(nums)
    # Values are 1..n, so index children by value; 0 means no child.
    left, right = [0] * (n + 1), [0] * (n + 1)
    root = nums[0]
    # Insert every value in order. Each value is placed below a value already inserted.
    for v in nums[1:]:
        cur = root
        while True:
            if v < cur:
                if left[cur]:
                    cur = left[cur]
                else:
                    left[cur] = v
                    break
            else:
                if right[cur]:
                    cur = right[cur]
                else:
                    right[cur] = v
                    break
    # A child is always inserted after its parent, so in reverse order every subtree is finished before its root.
    size = [0] * (n + 1)
    ways = 1
    for node in reversed(nums):
        a = size[left[node]]
        b = size[right[node]]
        size[node] = a + b + 1
        mixes = comb(a + b, a)  # choose which a of the a + b places the left values take
        ways = ways * mixes % MOD
    return (ways - 1) % MOD
