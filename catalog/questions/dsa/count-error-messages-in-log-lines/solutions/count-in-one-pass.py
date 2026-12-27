def count_errors(lines: list[str]) -> list[str]:
    counts = {}
    for line in lines:
        rest = line.split(' ', 1)[1]
        level, message = rest.split(': ', 1)
        if level == 'ERROR':
            counts[message] = counts.get(message, 0) + 1
    result = []
    for key in sorted(counts):
        result.append(f'{counts[key]} {key}')
    return result
