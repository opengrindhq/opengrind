def ips_with_server_errors(lines: list[str]) -> list[str]:
    # Wrong on purpose: only the status 500 is counted.
    found = set()
    for line in lines:
        parts = line.split(' ')
        if parts[8] == '500':
            found.add(parts[0])
    return list(found)
