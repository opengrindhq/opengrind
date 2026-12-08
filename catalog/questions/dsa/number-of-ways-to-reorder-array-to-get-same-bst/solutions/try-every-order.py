from itertools import permutations

MOD = 10**9 + 7


def build(seq):
    # The tree as a set of (value, left child, right child), so two trees compare by shape.
    left, right = {}, {}
    root = seq[0]
    for v in seq[1:]:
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
    return frozenset((v, left.get(v), right.get(v)) for v in seq)


def num_of_ways(nums: list[int]) -> int:
    target = build(nums)
    count = sum(1 for p in permutations(nums) if build(p) == target)
    return (count - 1) % MOD
