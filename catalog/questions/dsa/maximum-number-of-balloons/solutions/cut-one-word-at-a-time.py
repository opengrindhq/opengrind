def max_number_of_balloons(text: str) -> int:
    letters = list(text)
    made = 0
    while True:
        spare = list(letters)  # the letters no copy has used yet
        for letter in "balloon":
            if letter not in spare:
                return made
            place = spare.index(letter)
            spare.pop(place)  # used: nothing else can take it
        letters = spare
        made += 1
