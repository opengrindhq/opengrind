def flood_fill(image: list[list[int]], sr: int, sc: int, color: int) -> list[list[int]]:
    old = image[sr][sc]
    if old == color:
        return image
    m, n = len(image), len(image[0])
    image[sr][sc] = color
    stack = [(sr, sc)]
    while stack:
        r, c = stack.pop()
        # A cell on one of its four sides that still has the old colour joins the region.
        joined = [(nr, nc) for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1))
                  if 0 <= nr < m and 0 <= nc < n and image[nr][nc] == old]
        for nr, nc in joined:
            image[nr][nc] = color
        stack.extend(joined)
    return image
