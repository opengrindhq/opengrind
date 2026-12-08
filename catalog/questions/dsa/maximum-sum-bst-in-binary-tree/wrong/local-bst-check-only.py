def max_sum_b_s_t(root) -> int:
  max_sum = 0

  def dfs(node):
    nonlocal max_sum
    if not node:
      return (True, 0)
    left_valid, left_sum = dfs(node.left)
    right_valid, right_sum = dfs(node.right)

    left_ok = not node.left or node.left.val < node.val
    right_ok = not node.right or node.val < node.right.val

    if left_valid and right_valid and left_ok and right_ok:
      curr = node.val + left_sum + right_sum
      max_sum = max(max_sum, curr)
      return (True, curr)
    return (False, 0)

  dfs(root)
  return max_sum
