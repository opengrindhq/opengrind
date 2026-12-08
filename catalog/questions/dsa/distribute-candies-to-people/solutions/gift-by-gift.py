def distribute_candies(candies: int, num_people: int) -> list[int]:
    result = [0] * num_people
    gift, person = 1, 0
    while candies > 0:
        # The last gift is cut short when fewer candies are left than the gift size.
        amount = min(gift, candies)
        result[person] += amount
        candies -= amount
        gift += 1
        person = (person + 1) % num_people
    return result
