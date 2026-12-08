def ips_with_server_errors(lines: list[str]) -> list[str]:
    found = set()
    for line in lines:
        ip = line.split(' ', 1)[0]
        status = line.split('"')[2].split()[0]
        if status[0] == '5':
            found.add(ip)
    return list(found)
