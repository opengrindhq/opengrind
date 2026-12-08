def csv_to_json(text: str) -> str:
    # Wrong on purpose: every line after the header is a row, even an empty one at the end.
    lines = text.split("\n")
    header = lines[0].split(",")
    objects = []
    for line in lines[1:]:
        values = line.split(",")
        pairs = [f'"{key}":"{value}"' for key, value in zip(header, values)]
        objects.append("{" + ",".join(pairs) + "}")
    return "[" + ",".join(objects) + "]"
