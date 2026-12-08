HOUR_LIGHTS = [1, 2, 4, 8]
MINUTE_LIGHTS = [1, 2, 4, 8, 16, 32]


def read_binary_watch(turned_on: int) -> list[str]:
    lights = [("h", v) for v in HOUR_LIGHTS] + [("m", v) for v in MINUTE_LIGHTS]
    answer = []

    def choose(start: int, left: int, hour: int, minute: int) -> None:
        if left == 0:
            if hour < 12 and minute < 60:
                answer.append(f"{hour}:{minute:02d}")
            return
        for i in range(start, len(lights)):
            kind, value = lights[i]
            if kind == "h":
                choose(i + 1, left - 1, hour + value, minute)
            else:
                choose(i + 1, left - 1, hour, minute + value)

    choose(0, turned_on, 0, 0)
    return answer
