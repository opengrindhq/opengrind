from math import comb

MOD = 10**9 + 7


def num_of_ways(nums: list[int]) -> int:
    left, right = {}, {}
    root = nums[0]
    # Insert every value in order. Each value is placed below a value already inserted.
    for v in nums[1:]:
        cur = root
        while True:
            if v < cur:
                if cur in left:
                    cur = left[cur]
                else:
                    left[cur] = v
                    break
            else:
                if cur in right:
                    cur = right[cur]
                else:
                    right[cur] = v
                    break
    # A child is always inserted after its parent, so in reverse order every subtree is finished before its root.
    size = {}
    ways = 1
    for v in reversed(nums):
        a = size.get(left.get(v), 0)
        b = size.get(right.get(v), 0)
        size[v] = a + b + 1
        ways = ways * comb(a + b, a) % MOD
    return (ways - 1) % MOD
