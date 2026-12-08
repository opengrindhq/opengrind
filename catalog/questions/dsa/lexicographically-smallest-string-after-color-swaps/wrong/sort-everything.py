def smallest_after_color_swaps(s: str, colors: str) -> str:
    # Wrong on purpose: treats every pair of letters as swappable and sorts them.
    return ''.join(sorted(s))
