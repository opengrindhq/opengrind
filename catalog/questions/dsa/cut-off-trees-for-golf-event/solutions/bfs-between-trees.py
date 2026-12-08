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

  def bfs(sr: int, sc: int, tr: int, tc: int) -> int:
    if sr == tr and sc == tc:
      return 0
    q = deque([(sr, sc, 0)])
    visited = [[False] * n for _ in range(m)]
    visited[sr][sc] = True

    while q:
      r, c, d = q.popleft()
      for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
        nr, nc = r + dr, c + dc
        if 0 <= nr < m and 0 <= nc < n and not visited[nr][nc]:
          if forest[nr][nc] != 0:
            if nr == tr and nc == tc:
              return d + 1
            visited[nr][nc] = True
            q.append((nr, nc, d + 1))
    return -1

  cr, cc = 0, 0
  total = 0
  for _, tr, tc in trees:
    dist = bfs(cr, cc, tr, tc)
    if dist == -1:
      return -1
    total += dist
    cr, cc = tr, tc

  return total
