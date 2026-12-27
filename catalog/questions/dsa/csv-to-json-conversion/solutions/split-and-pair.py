def csv_to_json(text: str) -> str:
    pieces = text.split("\n")
    lines = []
    for piece in pieces:
        if piece != "":
            lines.append(piece)

    header = lines[0].split(",")
    objects = []
    for row in lines[1:]:
        values = row.split(",")
        pairs = []
        for c in range(len(header)):
            key = header[c]
            value = values[c]
            pairs.append(f'"{key}":"{value}"')
        objects.append("{" + ",".join(pairs) + "}")
    return "[" + ",".join(objects) + "]"
