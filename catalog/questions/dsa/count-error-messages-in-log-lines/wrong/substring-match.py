def count_errors(lines: list[str]) -> list[str]:
    # Wrong on purpose: any line containing ERROR followed by a colon and a space counts,
    # even when that text sits inside the message of an INFO or WARN line.
    counts = {}
    for line in lines:
        if 'ERROR: ' in line:
            message = line.split('ERROR: ', 1)[1]
            counts[message] = counts.get(message, 0) + 1
    return [f'{counts[message]} {message}' for message in sorted(counts)]
