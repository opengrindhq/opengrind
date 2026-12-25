def num_tile_possibilities(tiles):
    left = {}
    for letter in tiles:
        left[letter] = left.get(letter, 0) + 1

    def extend(prefix):
        # Count every row that starts with this prefix and is longer than it.
        total = 0
        for letter in left:  # each letter once, however many tiles of it are left
            if left[letter] > 0:
                row = prefix + letter
                left[letter] -= 1
                total += 1 + extend(row)
                left[letter] += 1  # put the tile back
        return total

    return extend("")
