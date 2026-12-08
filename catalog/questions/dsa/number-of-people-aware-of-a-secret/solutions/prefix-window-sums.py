MOD = 10**9 + 7


def people_aware_of_secret(n: int, delay: int, forget: int) -> int:
    # learned[day]: people who first hear the secret that day. prefix[day]: learned[1] + ... + learned[day], modulo MOD.
    learned = [0] * (n + 1)
    prefix = [0] * (n + 1)
    learned[1] = 1
    prefix[1] = 1
    for day in range(2, n + 1):
        # Someone who learned it on day d passes it on from day d + delay to d + forget - 1,
        # so today's new learners come from the days in [day - forget + 1, day - delay].
        if day - delay >= 1:
            learned[day] = (prefix[day - delay] - prefix[max(0, day - forget)]) % MOD
        prefix[day] = (prefix[day - 1] + learned[day]) % MOD
    # Still knowing it at the end of day n: learned on the days after n - forget.
    return (prefix[n] - prefix[max(0, n - forget)]) % MOD
