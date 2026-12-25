def distribute_candies(candies: int, num_people: int) -> list[int]:
    result = [0] * num_people
    person, gift, given_in_gift = 0, 1, 0
    for _ in range(candies):
        result[person] += 1
        given_in_gift += 1
        if given_in_gift == gift:
            # The gift is complete: move to the next person, with a gift one candy bigger.
            given_in_gift = 0
            gift += 1
            person = (person + 1) % num_people
    return result
