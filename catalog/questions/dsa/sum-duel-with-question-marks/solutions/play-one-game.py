def sum_game(num: str) -> bool:
    half = len(num) // 2
    board = list(num)
    spots = []
    first = second = 0.0
    for i, ch in enumerate(num):
        if ch == "?":
            spots.append(i)
        # 4.5 is the middle of 0 to 9. Halves are exact in a float.
        worth = 4.5 if ch == "?" else int(ch)
        if i < half:
            first += worth
        else:
            second += worth
    if len(spots) % 2 == 1:
        return True

    leads = [first - second]
    for turn, spot in enumerate(spots):
        player = "Alice" if turn % 2 == 0 else "Bob"
        lead = leads[-1]
        if player == "Alice":
            shift = 4.5 if lead >= 0 else -4.5
        else:
            shift = max(-4.5, min(4.5, -lead))
        digit = int(4.5 + shift) if spot < half else int(4.5 - shift)
        board[spot] = str(digit)
        after = lead + shift
        leads.append(after)
    return leads[-1] != 0
