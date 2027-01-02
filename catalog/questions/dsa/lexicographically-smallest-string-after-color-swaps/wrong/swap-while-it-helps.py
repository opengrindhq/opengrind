def smallest_after_color_swaps(s: str, colors: str) -> str:
    # Wrong on purpose: only makes a swap when that swap alone improves the string.
    letters = list(s)
    changed = True
    while changed:
        changed = False
        for i in range(len(letters) - 1):
            left, right = letters[i], letters[i + 1]
            left_colour = colors[ord(left) - ord('a')]
            right_colour = colors[ord(right) - ord('a')]
            if left_colour != right_colour and right < left:
                letters[i], letters[i + 1] = right, left
                changed = True
    return ''.join(letters)
