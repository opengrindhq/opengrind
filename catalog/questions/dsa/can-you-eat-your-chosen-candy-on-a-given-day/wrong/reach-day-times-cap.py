def can_eat(candies_count, queries):
    # Wrong on purpose: counts only the candies eaten before the favorite day, not the ones on that day.
    prefix = [0]
    for c in candies_count:
        prefix.append(prefix[-1] + c)
    answer = []
    for favorite_type, favorite_day, daily_cap in queries:
        first = prefix[favorite_type]
        last = prefix[favorite_type + 1] - 1
        answer.append(favorite_day <= last and first <= favorite_day * daily_cap)
    return answer
