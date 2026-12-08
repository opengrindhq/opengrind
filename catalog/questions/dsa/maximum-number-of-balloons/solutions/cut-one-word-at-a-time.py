def max_number_of_balloons(text: str) -> int:
    letters = list(text)
    made = 0
    while True:
        spare = list(letters)
        for ch in "balloon":
            if ch not in spare:
                return made
            spare.remove(ch)
        letters = spare
        made += 1
