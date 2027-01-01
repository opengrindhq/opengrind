def average_income_by_country(countries: list[str], incomes: list[int]) -> list[str]:
    totals = {}
    counts = {}
    for country, income in zip(countries, incomes):
        totals[country] = totals.get(country, 0) + income
        counts[country] = counts.get(country, 0) + 1
    answer = []
    for name in sorted(totals):
        average = totals[name] // counts[name]
        answer.append(f'{name}={average}')
    return answer
