def count_servers(n: int, logs: list[list[int]], x: int, queries: list[int]) -> list[int]:
    # Wrong on purpose: the window leaves out requests at exactly q - x.
    answer = []
    for q in queries:
        busy = {server for server, time in logs if q - x < time <= q}
        answer.append(n - len(busy))
    return answer
