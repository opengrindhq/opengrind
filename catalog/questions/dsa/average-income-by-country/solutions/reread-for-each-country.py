def average_income_by_country(countries: list[str], incomes: list[int]) -> list[str]:
    names = sorted(set(countries))
    answer = []
    for name in names:
        total = 0
        count = 0
        for country, income in zip(countries, incomes):
            if country == name:
                total += income
                count += 1
        average = total // count
        answer.append(f'{name}={average}')
    return answer
