def display_table(orders):
    # Wrong on purpose: table numbers are kept as text, so "10" sorts before "2".
    items = sorted({food for _, _, food in orders})
    column = {food: c for c, food in enumerate(items)}
    tallies = {}
    for _, table, food in orders:
        if table not in tallies:
            tallies[table] = [0] * len(items)
        tallies[table][column[food]] += 1
    rows = [["Table"] + items]
    for table in sorted(tallies):
        rows.append([table] + [str(count) for count in tallies[table]])
    return rows
