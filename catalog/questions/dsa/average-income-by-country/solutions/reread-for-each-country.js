function averageIncomeByCountry(countries, incomes) {
    const names = [...new Set(countries)].sort();
    const answer = [];
    for (const name of names) {
        let total = 0;
        let count = 0;
        for (let i = 0; i < countries.length; i++) {
            if (countries[i] === name) {
                total += incomes[i];
                count += 1;
            }
        }
        const average = Math.floor(total / count);
        answer.push(`${name}=${average}`);
    }
    return answer;
}
