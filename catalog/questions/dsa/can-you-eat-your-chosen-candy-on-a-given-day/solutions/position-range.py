def can_eat(candies_count, queries):
    prefix = [0]
    for c in candies_count:
        prefix.append(prefix[-1] + c)
    answer = []
    for favorite_type, favorite_day, daily_cap in queries:
        first = prefix[favorite_type]
        last = prefix[favorite_type + 1] - 1
        answer.append(favorite_day <= last and first <= (favorite_day + 1) * daily_cap - 1)
    return answer
