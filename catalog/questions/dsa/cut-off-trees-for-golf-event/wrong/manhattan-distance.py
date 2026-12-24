def cut_off_tree(forest: list[list[int]]) -> int:
  if forest[0][0] == 0:
    return -1
  m, n = len(forest), len(forest[0])
  trees = []
  for r in range(m):
    for c in range(n):
      if forest[r][c] > 1:
        trees.append((forest[r][c], r, c))
  trees.sort()
  total = 0
  cr, cc = 0, 0
  for _, tr, tc in trees:
    rows = abs(tr - cr)
    cols = abs(tc - cc)
    leg = rows + cols
    total += leg
    cr, cc = tr, tc
  return total
