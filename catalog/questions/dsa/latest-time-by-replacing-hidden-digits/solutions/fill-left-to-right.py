def maximum_time(time: str) -> str:
    digits = list(time)
    for place in (0, 1, 3, 4):
        if digits[place] != "?":
            continue
        # The largest digit here that can still end up in a real time.
        if place == 0:
            # A first hour digit of 2 needs a second one of 0 to 3, or one that is still hidden.
            largest = 2 if digits[1] in "?0123" else 1
        elif place == 1:
            largest = 3 if digits[0] == "2" else 9
        elif place == 3:
            largest = 5
        else:
            largest = 9
        digits[place] = str(largest)
    return "".join(digits)
