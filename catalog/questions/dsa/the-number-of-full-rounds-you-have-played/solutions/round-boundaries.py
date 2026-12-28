def number_of_rounds(login_time: str, logout_time: str) -> int:
    def minutes(clock: str) -> int:
        hours, mins = clock.split(":")
        return int(hours) * 60 + int(mins)

    start = minutes(login_time)
    end = minutes(logout_time)
    if end < start:
        end += 24 * 60
    first_start = -(-start // 15) * 15  # the first round that starts at or after the login
    last_end = end // 15 * 15  # the last round that ends at or before the logout
    rounds = (last_end - first_start) // 15
    return max(0, rounds)  # below 0 when login and logout fall inside one round
