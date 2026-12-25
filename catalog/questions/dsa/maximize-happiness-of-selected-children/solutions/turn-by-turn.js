function maximumHappinessSum(happiness, k) {
    const values = [...happiness];
    const available = values.map((_, i) => i);
    let total = 0;
    for (let turn = 0; turn < k; turn++) {
        let at = 0;
        for (let j = 1; j < available.length; j++) {
            if (values[available[j]] > values[available[at]]) at = j;
        }
        const pick = available[at];
        total += values[pick];
        available.splice(at, 1);
        for (const i of available) {
            if (values[i] > 0) values[i]--;
        }
    }
    return total;
}
