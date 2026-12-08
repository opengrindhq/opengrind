def min_insertions(s):
    # Compares the number of opening and closing brackets, ignoring their order.
    opens = s.count("(")
    closes = len(s) - opens
    return max(0, 2 * opens - closes)
