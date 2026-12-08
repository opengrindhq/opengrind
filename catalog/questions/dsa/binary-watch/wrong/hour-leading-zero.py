def read_binary_watch(turned_on: int) -> list[str]:
    # Wrong on purpose: pads the hour to two digits, as digital clocks do.
    answer = []
    for hour in range(12):
        for minute in range(60):
            if bin(hour).count("1") + bin(minute).count("1") == turned_on:
                answer.append(f"{hour:02d}:{minute:02d}")
    return answer
