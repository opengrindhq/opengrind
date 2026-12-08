def num_tile_possibilities(tiles):
    left = {}
    for letter in tiles:
        left[letter] = left.get(letter, 0) + 1

    def extend():
        # Count every row that starts from the current prefix, one letter at a time.
        total = 0
        for letter in left:
            if left[letter] > 0:
                left[letter] -= 1
                total += 1 + extend()
                left[letter] += 1
        return total

    return extend()
