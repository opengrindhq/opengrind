function numTeams(rating) {
    const n = rating.length;
    let total = 0;
    for (let j = 1; j < n - 1; j++) {
        let leftLower = 0;
        let rightHigher = 0;
        for (let i = 0; i < j; i++) {
            if (rating[i] < rating[j]) leftLower++;
        }
        for (let k = j + 1; k < n; k++) {
            if (rating[k] > rating[j]) rightHigher++;
        }
        const leftHigher = j - leftLower;
        const rightLower = (n - 1 - j) - rightHigher;
        total += leftLower * rightHigher + leftHigher * rightLower;
    }
    return total;
}
