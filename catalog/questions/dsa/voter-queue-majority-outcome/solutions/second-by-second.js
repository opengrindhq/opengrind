function electionOutcome(queue) {
    const n = queue.length;
    let aRow = queue.replaceAll('B', '-'); // only the A supporters
    let bRow = queue.replaceAll('A', '-'); // only the B supporters
    const outcome = queue.split('');
    let waiting = [];
    for (let i = 0; i < n; i++) {
        if (queue[i] === '-') waiting.push(i);
    }
    let second = 0;
    while (waiting.length > 0 && second < n - 1) {
        second++;
        aRow = aRow.slice(1) + '-';    // every A supporter moves one place left
        bRow = '-' + bRow.slice(0, -1); // every B supporter moves one place right
        const still = [];
        for (const i of waiting) {
            const aHere = aRow[i] === 'A';
            const bHere = bRow[i] === 'B';
            if (aHere && bHere) outcome[i] = 'tie';
            else if (aHere) outcome[i] = 'A';
            else if (bHere) outcome[i] = 'B';
            else still.push(i);
        }
        waiting = still;
    }
    let a = 0, b = 0;
    for (const result of outcome) {
        if (result === 'A') a++;
        else if (result === 'B') b++;
    }
    if (a > b) return "A";
    if (b > a) return "B";
    return "TIE";
}
