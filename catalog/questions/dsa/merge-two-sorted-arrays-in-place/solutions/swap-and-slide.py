def merge_in_place(first: list[int], second: list[int]) -> None:
    for i in range(len(first)):
        # The smallest value left is first[i] or the front of second.
        if first[i] > second[0]:
            place = 0
            first[i], second[0] = second[0], first[i]
            # Slide the value that came in until second is in order again.
            while place + 1 < len(second) and second[place] > second[place + 1]:
                place += 1
                second[place - 1], second[place] = second[place], second[place - 1]
