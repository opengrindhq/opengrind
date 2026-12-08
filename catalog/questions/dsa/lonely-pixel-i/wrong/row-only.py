def count_lonely_pixels(picture):
    # Wrong on purpose: only the row is checked, so a pixel with another black pixel in its column is counted.
    total = 0
    for row in picture:
        if sum(1 for cell in row if cell == "B") == 1:
            total += 1
    return total
