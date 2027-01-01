def average_income_by_country(countries: list[str], incomes: list[int]) -> list[str]:
    # Wrong on purpose: keeps only an average and blends each new income into it, half and half.
    averages = {}
    for country, income in zip(countries, incomes):
        if country in averages:
            averages[country] = (averages[country] + income) // 2
        else:
            averages[country] = income
    return [f'{name}={averages[name]}' for name in sorted(averages)]
