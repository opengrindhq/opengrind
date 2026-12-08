def display_table(orders: list[list[str]]) -> list[list[str]]:
    items = sorted({food for _, _, food in orders})
    column = {food: c for c, food in enumerate(items)}
    # One row of counts per table number, one count for each item.
    tallies = {}
    for _, table, food in orders:
        number = int(table)
        if number not in tallies:
            tallies[number] = [0] * len(items)
        tallies[number][column[food]] += 1
    rows = [["Table"] + items]
    for number in sorted(tallies):
        rows.append([str(number)] + [str(count) for count in tallies[number]])
    return rows
