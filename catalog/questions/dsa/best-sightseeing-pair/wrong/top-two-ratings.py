def max_score_sightseeing_pair(values):
    # Wrong on purpose: scores only the two highest-rated spots, wherever they are on the route.
    order = sorted(range(len(values)), key=lambda i: -values[i])
    a, b = sorted(order[:2])
    return values[a] + values[b] + a - b
