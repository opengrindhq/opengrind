def can_eat(candies_count, queries):
    prefix = [0]  # prefix[t] is how many candies come before type t
    for i in range(len(candies_count)):
        before = prefix[i]
        through = before + candies_count[i]
        prefix.append(through)
    answer = []
    for favorite_type, favorite_day, daily_cap in queries:
        first = prefix[favorite_type]
        after = prefix[favorite_type + 1]  # the next type starts here
        last = after - 1
        nearest = favorite_day  # one candy a day
        furthest = (favorite_day + 1) * daily_cap - 1  # the full cap every day
        answer.append(nearest <= last and first <= furthest)
    return answer
