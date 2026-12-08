def minimum_time_to_initial_state(word, k):
    n = len(word)
    t = 1
    while True:
        shift = t * k
        # Once the shifts cover the whole word, every character can be chosen to rebuild it.
        if shift >= n or word[shift:] == word[:n - shift]:
            return t
        t += 1
