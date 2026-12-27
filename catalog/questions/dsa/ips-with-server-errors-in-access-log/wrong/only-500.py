def ips_with_server_errors(lines: list[str]) -> list[str]:
    # Wrong on purpose: only the status 500 is counted.
    found = set()
    for line in lines:
        before, request, after = line.split('"')
        ip = before.split()[0]
        status = after.split()[0]
        if status == '500':
            found.add(ip)
    return list(found)
