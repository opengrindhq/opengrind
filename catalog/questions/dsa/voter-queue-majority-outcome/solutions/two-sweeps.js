function electionOutcome(queue) {
    const n = queue.length;
    const far = 2 * n + 5; // more than any real distance: no supporter on that side
    const distB = new Array(n).fill(far);
    const distA = new Array(n).fill(far);
    let lastB = -1;
    for (let i = 0; i < n; i++) {
        if (queue[i] === 'B') lastB = i;
        if (lastB >= 0) {
            const gapB = i - lastB;
            distB[i] = gapB;
        }
    }
    let nextA = -1;
    for (let i = n - 1; i >= 0; i--) {
        if (queue[i] === 'A') nextA = i;
        if (nextA >= 0) {
            const gapA = nextA - i;
            distA[i] = gapA;
        }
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
