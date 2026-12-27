def address_match(addresses: list[list[str]], query: list[str]) -> bool:
    for address in addresses:
        matches = True
        for i in range(4):
            # An empty query field accepts any value.
            if query[i] != "" and query[i] != address[i]:
                matches = False
                break
        if matches:
            return True
    return False
