function numTeams(rating) {
    const n = rating.length;
    let total = 0;
    for (let i = 0; i < n - 2; i++) {
        for (let j = i + 1; j < n - 1; j++) {
            for (let k = j + 1; k < n; k++) {
                const a = rating[i], b = rating[j], c = rating[k];
                const rises = a < b && b < c;
                const falls = a > b && b > c;
                if (rises || falls) total++;
            }
        }
    }
    return total;
}
