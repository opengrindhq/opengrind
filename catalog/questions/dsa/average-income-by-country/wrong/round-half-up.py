def average_income_by_country(countries: list[str], incomes: list[int]) -> list[str]:
    # Wrong on purpose: rounds to the nearest whole number, halves going up, instead of down.
    totals = {}
    counts = {}
    for country, income in zip(countries, incomes):
        totals[country] = totals.get(country, 0) + income
        counts[country] = counts.get(country, 0) + 1
    return [f'{name}={(totals[name] + counts[name] // 2) // counts[name]}' for name in sorted(totals)]
