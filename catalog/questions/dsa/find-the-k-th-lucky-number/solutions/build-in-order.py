def kth_lucky_number(k: int) -> str:
    lucky = [""]  # place 1 holds the empty start
    place = 1
    while len(lucky) <= k:
        parent = lucky[place - 1]
        lucky.append(parent + "4")
        lucky.append(parent + "7")
        place += 1
    return lucky[k]
