function electionOutcome(queue) {
    const n = queue.length;
    const far = 2 * n + 5;
    const distB = new Array(n).fill(far);
    const distA = new Array(n).fill(far);
    let lastB = -1;
    for (let i = 0; i < n; i++) {
        if (queue[i] === 'B') lastB = i;
        if (lastB >= 0) distB[i] = i - lastB;
    }
    let nextA = -1;
    for (let i = n - 1; i >= 0; i--) {
        if (queue[i] === 'A') nextA = i;
        if (nextA >= 0) distA[i] = nextA - i;
    }
    let a = 0, b = 0;
    for (let i = 0; i < n; i++) {
        const c = queue[i];
        if (c === 'A') a++;
        else if (c === 'B') b++;
        else if (distA[i] < distB[i]) a++;
        else if (distB[i] < distA[i]) b++;
    }
    if (a > b) return "A";
    if (b > a) return "B";
    return "TIE";
}
