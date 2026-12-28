def number_of_rounds(login_time: str, logout_time: str) -> int:
    # Wrong on purpose: the login is rounded down, so a round the player joined after it began still counts.
    def minutes(clock: str) -> int:
        hours, mins = clock.split(":")
        return int(hours) * 60 + int(mins)

    start = minutes(login_time)
    end = minutes(logout_time)
    if end < start:
        end += 24 * 60
    first_start = start // 15 * 15
    last_end = end // 15 * 15
    rounds = (last_end - first_start) // 15
    return rounds
