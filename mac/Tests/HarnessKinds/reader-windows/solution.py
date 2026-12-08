def scan(reader):
    return [reader.query(i, i + 1, i + 2, i + 3) for i in range(reader.length() - 3)]
