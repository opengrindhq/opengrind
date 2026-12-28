function roundRobinRanking(companies) {
    const lists = companies.map(c => [...c].sort((a, b) => b - a));
    const taken = new Array(lists.length).fill(0);
    const turns = [];
    for (let i = 0; i < lists.length; i++) {
        if (lists[i].length > 0) turns.push(i);
    }
    const out = [];
    let head = 0; // the front of the queue: shift() could cost a pass over the array
    while (head < turns.length) {
        const i = turns[head++];
        const place = taken[i];
        const product = lists[i][place];
        out.push(product);
        taken[i]++;
        if (taken[i] < lists[i].length) turns.push(i);
    }
    return out;
}
