def ips_with_server_errors(lines: list[str]) -> list[str]:
    found = set()
    for line in lines:
        before, request, after = line.split('"')  # the only two quotes are around the request
        ip = before.split()[0]
        status = after.split()[0]
        server_error = status[0] == '5'
        if server_error:
            found.add(ip)
    return list(found)
