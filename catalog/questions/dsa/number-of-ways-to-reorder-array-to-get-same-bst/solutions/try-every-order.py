from itertools import permutations

MOD = 10**9 + 7


def build(order):
    # Each node is a small dict, so two trees are equal when every value and every link is.
    root = {"val": order[0], "left": None, "right": None}
    for v in order[1:]:
        cur = root
        while True:
            side = "left" if v < cur["val"] else "right"
            if cur[side] is None:
                cur[side] = {"val": v, "left": None, "right": None}
                break
            cur = cur[side]
    return root


def num_of_ways(nums: list[int]) -> int:
    target = build(nums)
    count = 0
    for order in permutations(nums):
        tree = build(order)
        same = tree == target
        if same:
            count += 1
    return (count - 1) % MOD  # nums itself is one of the matches
