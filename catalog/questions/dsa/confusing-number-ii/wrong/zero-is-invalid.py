def count_confusing_numbers(n: int) -> int:
    # Wrong on purpose: treats 0 as a digit that cannot be turned.
    rotate = {"1": "1", "6": "9", "8": "8", "9": "6"}
    count = 0
    for x in range(1, n + 1):
        text = str(x)
        can_turn = all(c in rotate for c in text)
        if can_turn:
            turned = int("".join(rotate[c] for c in reversed(text)))
            if turned != x:
                count += 1
    return count
