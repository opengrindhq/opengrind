def largest_unbuyable_price(first: int, second: int) -> int:
    can_make = [True]
    price = 0
    in_a_row = 0
    answer = 0
    while in_a_row < first:
        price += 1
        without_first = price - first
        without_second = price - second
        from_first = without_first >= 0 and can_make[without_first]
        from_second = without_second >= 0 and can_make[without_second]
        can_make.append(from_first or from_second)
        if can_make[price]:
            in_a_row += 1
        else:
            in_a_row = 0
            answer = price
    return answer
