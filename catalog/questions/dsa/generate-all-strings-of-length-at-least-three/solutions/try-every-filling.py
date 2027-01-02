def all_strings(chars: list[str]) -> list[str]:
    result = []
    strings = ['']
    for size in range(1, len(chars) + 1):
        grown = []
        for string in strings:
            for char in chars:
                longer = string + char
                grown.append(longer)
                # A set drops repeats, so it is smaller when a character was used twice.
                if size >= 3 and len(set(longer)) == size:
                    result.append(longer)
        strings = grown
    return result
