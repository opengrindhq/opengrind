function findJudge(n, trust) {
    const needed = n - 1; // everybody except the judge
    for (let person = 1; person <= n; person++) {
        let trustsSomeone = false;
        for (const [a] of trust) {
            if (a === person) {
                trustsSomeone = true;
                break;
            }
        }
        if (trustsSomeone) continue;
        let received = 0;
        for (const [, b] of trust) {
            if (b === person) received++;
        }
        if (received === needed) return person;
    }
    return -1;
}
