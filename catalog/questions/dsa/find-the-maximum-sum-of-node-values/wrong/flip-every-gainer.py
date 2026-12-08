def maximum_value_sum(nums: list[int], k: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: take the larger value of every node, ignoring that each move changes two nodes.
    return sum(max(x, x ^ k) for x in nums)
