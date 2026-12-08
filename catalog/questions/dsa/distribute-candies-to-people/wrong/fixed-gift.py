def distribute_candies(candies: int, num_people: int) -> list[int]:
    # Wrong on purpose: the gift size starts again at 1 each time the row wraps round.
    result = [0] * num_people
    person = 0
    gift = 1
    while candies > 0:
        amount = min(gift, candies)
        result[person] += amount
        candies -= amount
        person += 1
        if person == num_people:
            person = 0
            gift = 1
        else:
            gift += 1
    return result
