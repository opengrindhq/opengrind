def longest_built_string(x, y, z):
    # Each pair is one AA and one BB, so the smaller count sets how many there are.
    pairs = min(x, y)
    # The kind with more pieces can add one extra at an end. Equal counts leave nothing to add.
    extra = 0 if x == y else 1
    # Every AB piece fits too.
    pieces = 2 * pairs + extra + z
    return 2 * pieces
