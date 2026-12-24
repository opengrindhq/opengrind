def min_height_shelves(books: list[list[int]], shelf_width: int) -> int:
  n = len(books)
  best = [0] + [float("inf")] * n  # best[i]: the lowest total height for the first i books

  for i in range(1, n + 1):
    width = 0
    tallest = 0
    # The last shelf ends with book i - 1. Move its first book back one at a time.
    for start in range(i - 1, -1, -1):
      width += books[start][0]
      if width > shelf_width:
        break  # an earlier first book only makes the shelf wider
      tallest = max(tallest, books[start][1])
      before = best[start]
      total = before + tallest
      best[i] = min(best[i], total)

  return best[n]
