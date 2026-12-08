function findJudge(n, trust) {
    const trustsGiven = new Array(n + 1).fill(0);
    const trustsReceived = new Array(n + 1).fill(0);
    for (const [a, b] of trust) {
        trustsGiven[a]++;
        trustsReceived[b]++;
    }
    for (let person = 1; person <= n; person++) {
        if (trustsGiven[person] === 0 && trustsReceived[person] === n - 1) return person;
    }
    return -1;
}
