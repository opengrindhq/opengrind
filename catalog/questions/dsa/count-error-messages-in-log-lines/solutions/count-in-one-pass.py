def count_errors(lines: list[str]) -> list[str]:
    counts = {}
    for line in lines:
        rest = line.split(' ', 1)[1]
        level, message = rest.split(': ', 1)
        if level == 'ERROR':
            counts[message] = counts.get(message, 0) + 1
    return [f'{counts[message]} {message}' for message in sorted(counts)]
