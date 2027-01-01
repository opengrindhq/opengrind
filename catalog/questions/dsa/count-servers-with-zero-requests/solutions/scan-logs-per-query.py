def count_servers(n: int, logs: list[list[int]], x: int, queries: list[int]) -> list[int]:
    answer = []
    for q in queries:
        start = q - x
        busy = set()  # servers with at least one request inside the window
        for server, time in logs:
            if start <= time <= q:
                busy.add(server)
        answer.append(n - len(busy))
    return answer
