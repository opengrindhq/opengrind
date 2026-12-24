function findJudge(n, trust) {
    const trustsGiven = new Array(n + 1).fill(0);
    const trustsReceived = new Array(n + 1).fill(0);
    for (const [a, b] of trust) {
        trustsGiven[a]++;
        trustsReceived[b]++;
    }
    const needed = n - 1; // everybody except the judge
    for (let person = 1; person <= n; person++) {
        if (trustsGiven[person] === 0 && trustsReceived[person] === needed) return person;
    }
    return -1;
}
