def can_eat(candies_count, queries):
    answer = []
    for favorite_type, favorite_day, daily_cap in queries:
        first = 0
        for i in range(favorite_type):
            first += candies_count[i]
        last = first + candies_count[favorite_type] - 1
        nearest = favorite_day  # one candy a day
        furthest = (favorite_day + 1) * daily_cap - 1  # the full cap every day
        answer.append(nearest <= last and first <= furthest)
    return answer
