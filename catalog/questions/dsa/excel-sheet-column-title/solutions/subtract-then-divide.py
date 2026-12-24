def convert_to_title(column_number: int) -> str:
    letters = []
    n = column_number
    while n > 0:
        earlier = n - 1  # the columns before column n
        rows = earlier // 26  # full rows of 26 among them
        place = earlier % 26  # where column n sits in its own row, 0 to 25
        letter = chr(ord("A") + place)
        letters.append(letter)
        n = rows  # the letters in front are the name of this column
    return "".join(reversed(letters))
