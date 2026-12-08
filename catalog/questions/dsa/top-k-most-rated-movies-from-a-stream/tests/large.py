N = 100_000


# Ratings spread over 3,000 movies, with a top call about one time in ten.
def big_stream(rng):
    calls = ['TopMovies']
    inputs = [[100]]
    for _ in range(N - 1):
        if rng.int(1, 10) == 1:
            calls.append('top')
            inputs.append([])
        else:
            calls.append('rate')
            inputs.append(['m' + str(rng.int(1, 3000))])
    return {'calls': calls, 'inputs': inputs}


# One call in ten asks for the top list over 2,000 movies, so re-sorting on every call is too slow.
def busy_top(rng):
    calls = ['TopMovies']
    inputs = [[37]]
    for _ in range(N - 1):
        if rng.int(1, 10) == 1:
            calls.append('top')
            inputs.append([])
        else:
            calls.append('rate')
            inputs.append(['m' + str(rng.int(1, 2000))])
    return {'calls': calls, 'inputs': inputs}


# 40,000 distinct movies each rated once in random order, then 59,998 random ratings, then one top call.
def many_titles(rng):
    ids = list(range(1, 40001))
    rng.shuffle(ids)
    calls = ['TopMovies']
    inputs = [[100]]
    for i in ids:
        calls.append('rate')
        inputs.append(['m' + str(i)])
    for _ in range(59998):
        calls.append('rate')
        inputs.append(['m' + str(rng.int(1, 40000))])
    calls.append('top')
    inputs.append([])
    return {'calls': calls, 'inputs': inputs}
