def flood_fill(image: list[list[int]], sr: int, sc: int, color: int) -> list[list[int]]:
    # Wrong on purpose: the walk only looks right and down, so cells above and to the left are missed.
    old = image[sr][sc]
    if old == color:
        return image
    m, n = len(image), len(image[0])
    image[sr][sc] = color
    stack = [(sr, sc)]
    while stack:
        r, c = stack.pop()
        for nr, nc in ((r + 1, c), (r, c + 1)):
            if nr < m and nc < n and image[nr][nc] == old:
                image[nr][nc] = color
                stack.append((nr, nc))
    return image
