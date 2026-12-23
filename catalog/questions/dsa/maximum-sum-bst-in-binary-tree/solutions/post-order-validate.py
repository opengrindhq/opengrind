import sys

sys.setrecursionlimit(max(sys.getrecursionlimit(), 100_000))


def max_sum_b_s_t(root) -> int:
  # The empty tree is a search tree with sum 0.
  max_sum = 0

  # Reports (is a search tree, sum, smallest value, largest value) for the subtree at node.
  def dfs(node):
    nonlocal max_sum
    if not node:
      # An empty side never blocks its parent: its smallest is above everything, its largest below.
      return (True, 0, float("inf"), float("-inf"))

    left_is_bst, left_sum, left_min, left_max = dfs(node.left)
    right_is_bst, right_sum, right_min, right_max = dfs(node.right)

    is_bst = left_is_bst and right_is_bst and left_max < node.val < right_min
    curr_sum, min_val, max_val = 0, 0, 0
    if is_bst:
      curr_sum = node.val + left_sum + right_sum
      min_val = min(node.val, left_min)
      max_val = max(node.val, right_max)
      max_sum = max(max_sum, curr_sum)

    report = (is_bst, curr_sum, min_val, max_val)
    return report

  dfs(root)
  return max_sum
