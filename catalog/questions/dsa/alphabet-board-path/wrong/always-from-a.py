def alphabet_board_path(target: str) -> str:
    # Wrong on purpose: counts the moves to every letter from a, though the cursor stays on the last letter.
    out = []
    for ch in target:
        tr, tc = divmod(ord(ch) - ord("a"), 5)
        out.append("R" * tc + "D" * tr + "!")
    return "".join(out)
