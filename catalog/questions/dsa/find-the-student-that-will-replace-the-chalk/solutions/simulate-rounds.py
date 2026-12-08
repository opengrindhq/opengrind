def chalk_replacer(chalk, k):
    # Walk the class one student at a time, starting over after every full trip.
    while True:
        for i, use in enumerate(chalk):
            if k < use:
                return i
            k -= use
