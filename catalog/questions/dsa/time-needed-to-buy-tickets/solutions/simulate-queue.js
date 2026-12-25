function timeRequiredToBuy(tickets, k) {
    const queue = tickets.map((t, i) => [i, t]);
    let head = 0;
    let seconds = 0;
    while (true) {
        const [person, left] = queue[head];
        head++;
        seconds++;
        if (person === k && left === 1) {
            return seconds;
        }
        if (left > 1) {
            queue.push([person, left - 1]);
        }
    }
}
