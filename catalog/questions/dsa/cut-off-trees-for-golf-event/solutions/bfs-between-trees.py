from collections import deque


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

  def bfs(steps: list[list[int]], sr: int, sc: int, tr: int, tc: int) -> int:
    steps[sr][sc] = 0
    if sr == tr and sc == tc:
      return 0
    queue = deque([(sr, sc)])
    while queue:
      r, c = queue.popleft()
      for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
        nr, nc = r + dr, c + dc
        if 0 <= nr < m and 0 <= nc < n and forest[nr][nc] != 0 and steps[nr][nc] == -1:
          steps[nr][nc] = steps[r][c] + 1
          if nr == tr and nc == tc:
            return steps[nr][nc]
          queue.append((nr, nc))
    return -1

  total = 0
  cr, cc = 0, 0
  for _, tr, tc in trees:
    steps = [[-1] * n for _ in range(m)]
    leg = bfs(steps, cr, cc, tr, tc)
    if leg == -1:
      return -1
    total += leg
    cr, cc = tr, tc
  return total
