def distribute_candies(candies: int, num_people: int) -> list[int]:
    # Wrong on purpose: every gift is given in full, even when fewer candies are left than the gift.
    result = [0] * num_people
    gift, person = 1, 0
    while candies > 0:
        result[person] += gift
        candies -= gift
        gift += 1
        person = (person + 1) % num_people
    return result
