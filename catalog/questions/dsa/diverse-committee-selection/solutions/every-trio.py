def count_committees(men: int, women: int) -> int:
    people = men + women  # persons 0 to men - 1 are the men, the rest are the women
    count = 0
    for first in range(people - 2):
        for second in range(first + 1, people - 1):
            for third in range(second + 1, people):
                picked_men = (first < men) + (second < men) + (third < men)
                picked_women = 3 - picked_men
                if picked_men > 0 and picked_women > 0:
                    count += 1
    return count
