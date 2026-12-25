def is_self_crossing(distance: list[int]) -> bool:
    for i in range(3, len(distance)):
        leg = distance[i]
        one_back = distance[i - 1]
        two_back = distance[i - 2]
        three_back = distance[i - 3]
        four_back = distance[i - 4] if i >= 4 else 0
        five_back = distance[i - 5] if i >= 5 else 0
        # How far ahead the near end of the leg four back is, and the whole leg five back.
        gap = two_back - four_back

        # The new leg cuts across the leg three back.
        if one_back <= three_back and leg >= two_back:
            return True
        # The new leg runs into the end of the leg four back, on the same line.
        if i >= 4 and one_back == three_back and leg >= gap:
            return True
        # The new leg meets the leg five back from outside.
        if i >= 5 and gap >= 0 and one_back <= three_back and one_back + five_back >= three_back and leg >= gap:
            return True
    return False
