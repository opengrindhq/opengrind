from collections import deque


def cut_off_tree(forest: list[list[int]]) -> int:
  if not forest or not forest[0] or forest[0][0] == 0:
    return -1
  m, n = len(forest), len(forest[0])
  trees = []
  for r in range(m):
    for c in range(n):
      if forest[r][c] > 1:
        trees.append((forest[r][c], r, c))
  trees.sort()

  cut = set()
  cr, cc = 0, 0
  total = 0

  for _, tr, tc in trees:
    if cr == tr and cc == tc:
      cut.add((tr, tc))
      continue
    q = deque([(cr, cc, 0)])
    visited = [[False] * n for _ in range(m)]
    visited[cr][cc] = True
    reached = -1
    while q:
      r, c, d = q.popleft()
      if r == tr and c == tc:
        reached = d
        break
      for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
        nr, nc = r + dr, c + dc
        if 0 <= nr < m and 0 <= nc < n and not visited[nr][nc]:
          val = forest[nr][nc]
          if val == 0:
            continue
          if val > 1 and (nr, nc) not in cut and (nr, nc) != (tr, tc):
            continue
          visited[nr][nc] = True
          q.append((nr, nc, d + 1))
    if reached == -1:
      return -1
    total += reached
    cut.add((tr, tc))
    cr, cc = tr, tc
  return total
