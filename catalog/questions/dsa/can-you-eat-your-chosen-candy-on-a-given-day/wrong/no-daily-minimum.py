def can_eat(candies_count, queries):
    # Wrong on purpose: checks the reach of the day's cap, and forgets that the type may already be gone.
    prefix = [0]
    for c in candies_count:
        prefix.append(prefix[-1] + c)
    answer = []
    for favorite_type, favorite_day, daily_cap in queries:
        answer.append(prefix[favorite_type] <= (favorite_day + 1) * daily_cap - 1)
    return answer
