def min_height_shelves(books: list[list[int]], shelf_width: int) -> int:
  finished = 0  # the heights of the shelves already closed
  width = 0
  tallest = 0
  start = 0  # the first book on the open shelf
  total = 0
  for i in range(len(books)):
    thickness, height = books[i]
    if width + thickness <= shelf_width:
      width += thickness
      tallest = max(tallest, height)
    else:
      finished += tallest
      start = i
      width = thickness
      tallest = height
    total = finished + tallest
  return total
