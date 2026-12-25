function numTeams(rating) {
    const n = rating.length;
    let total = 0;
    for (let j = 1; j < n - 1; j++) {
        const mid = rating[j];
        let leftLower = 0;
        let rightHigher = 0;
        for (let i = 0; i < j; i++) {
            if (rating[i] < mid) leftLower++;
        }
        for (let k = j + 1; k < n; k++) {
            if (rating[k] > mid) rightHigher++;
        }
        const leftHigher = j - leftLower;
        const rightLower = (n - 1 - j) - rightHigher;
        const rising = leftLower * rightHigher;
        const falling = leftHigher * rightLower;
        const teams = rising + falling;
        total += teams;
    }
    return total;
}
