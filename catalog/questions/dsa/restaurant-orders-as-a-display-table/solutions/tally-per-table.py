def display_table(orders: list[list[str]]) -> list[list[str]]:
    foods = set()
    for _, _, food in orders:
        foods.add(food)
    items = sorted(foods)
    column = {item: c for c, item in enumerate(items)}
    # Table number -> one count per item, in column order.
    tallies = {}
    for _, table, item in orders:
        number = int(table)
        if number not in tallies:
            tallies[number] = [0] * len(items)
        row = tallies[number]
        c = column[item]
        row[c] += 1
    rows = [["Table"] + items]
    for next_table in sorted(tallies):
        line = [str(next_table)]
        for count in tallies[next_table]:
            line.append(str(count))
        rows.append(line)
    return rows
