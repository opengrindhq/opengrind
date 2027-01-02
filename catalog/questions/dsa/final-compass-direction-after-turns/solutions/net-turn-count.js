function finalDirection(moves) {
    const names = 'NESW';
    let net = 0;
    for (const turn of moves) {
        if (turn === 'R') {
            net += 1;
        } else {
            net -= 1;
        }
    }
    // % keeps the sign of net here, so add 4 before the last %.
    const place = ((net % 4) + 4) % 4;
    return names[place];
}
