def read_binary_watch(turned_on: int) -> list[str]:
    # Wrong on purpose: an off-by-one on the hour range, so 12 is allowed.
    answer = []
    for hour in range(13):
        for minute in range(60):
            if bin(hour).count("1") + bin(minute).count("1") == turned_on:
                answer.append(f"{hour}:{minute:02d}")
    return answer
