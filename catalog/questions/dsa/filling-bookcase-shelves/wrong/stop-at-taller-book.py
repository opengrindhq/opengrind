def min_height_shelves(books: list[list[int]], shelf_width: int) -> int:
  n = len(books)
  dp = [0] * (n + 1)

  for i in range(1, n + 1):
    width = 0
    max_h = 0
    dp[i] = float("inf")
    for j in range(i - 1, -1, -1):
      width += books[j][0]
      if width > shelf_width:
        break
      if max_h and books[j][1] > max_h:
        break
      max_h = max(max_h, books[j][1])
      dp[i] = min(dp[i], dp[j] + max_h)

  return dp[n]
