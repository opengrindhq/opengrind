def ips_with_server_errors(lines: list[str]) -> list[str]:
    # Wrong on purpose: the status is taken to be the ninth word, however many words the request has.
    found = set()
    for line in lines:
        words = line.split(' ')
        ip = words[0]
        tail = words[5:]  # from the sixth word, where the request begins
        ninth = tail[3]
        looks_right = ninth.isdigit()
        if ninth[0] == '5':
            found.add(ip)
    return list(found)
