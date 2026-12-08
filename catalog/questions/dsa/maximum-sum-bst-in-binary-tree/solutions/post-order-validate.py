import sys

sys.setrecursionlimit(max(sys.getrecursionlimit(), 100_000))


def max_sum_b_s_t(root) -> int:
  max_sum = 0

  def dfs(node):
    nonlocal max_sum
    if not node:
      return (True, 0, float("inf"), float("-inf"))

    left_is_bst, left_sum, left_min, left_max = dfs(node.left)
    right_is_bst, right_sum, right_min, right_max = dfs(node.right)

    if left_is_bst and right_is_bst and left_max < node.val < right_min:
      curr_sum = node.val + left_sum + right_sum
      if curr_sum > max_sum:
        max_sum = curr_sum
      return (
          True,
          curr_sum,
          min(node.val, left_min),
          max(node.val, right_max),
      )

    return (False, 0, 0, 0)

  dfs(root)
  return max_sum
