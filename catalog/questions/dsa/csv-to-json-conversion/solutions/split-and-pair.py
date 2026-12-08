def csv_to_json(text: str) -> str:
    lines = [line for line in text.split("\n") if line != ""]
    header = lines[0].split(",")
    objects = []
    for line in lines[1:]:
        values = line.split(",")
        pairs = [f'"{key}":"{value}"' for key, value in zip(header, values)]
        objects.append("{" + ",".join(pairs) + "}")
    return "[" + ",".join(objects) + "]"
