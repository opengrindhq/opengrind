function averageIncomeByCountry(countries, incomes) {
    const totals = new Map();
    const counts = new Map();
    for (let i = 0; i < countries.length; i++) {
        totals.set(countries[i], (totals.get(countries[i]) || 0) + incomes[i]);
        counts.set(countries[i], (counts.get(countries[i]) || 0) + 1);
    }
    const answer = [];
    for (const name of [...totals.keys()].sort()) {
        const average = Math.floor(totals.get(name) / counts.get(name));
        answer.push(`${name}=${average}`);
    }
    return answer;
}
