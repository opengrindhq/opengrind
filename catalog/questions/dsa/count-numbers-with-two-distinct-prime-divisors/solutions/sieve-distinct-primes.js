function countTwoPrimeDivisors(n) {
    const distinct = new Array(n + 1).fill(0);
    for (let p = 2; p <= n; p++) {
        if (distinct[p] === 0) {
            for (let m = p; m <= n; m += p) distinct[m]++;
        }
    }
    let answer = 0;
    for (let k = 1; k <= n; k++) {
        if (distinct[k] === 2) answer++;
    }
    return answer;
}
