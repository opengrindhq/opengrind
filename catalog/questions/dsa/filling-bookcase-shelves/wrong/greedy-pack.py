def min_height_shelves(books: list[list[int]], shelf_width: int) -> int:
  total_h = 0
  curr_w = 0
  curr_h = 0
  for w, h in books:
    if curr_w + w <= shelf_width:
      curr_w += w
      curr_h = max(curr_h, h)
    else:
      total_h += curr_h
      curr_w = w
      curr_h = h
  total_h += curr_h
  return total_h
