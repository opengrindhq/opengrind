def top_rated_title(titles: list[str], ratings: list[int]) -> str:
    # Wrong on purpose: keeps the first movie with the top rating and never compares titles on ties.
    best = 0
    for i in range(1, len(ratings)):
        if ratings[i] > ratings[best]:
            best = i
    return titles[best]
