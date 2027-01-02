function finalDirection(moves) {
    const rightOf = { N: 'E', E: 'S', S: 'W', W: 'N' };
    const leftOf = { N: 'W', W: 'S', S: 'E', E: 'N' };
    let heading = 'N';
    for (const turn of moves) {
        if (turn === 'R') {
            heading = rightOf[heading];
        } else {
            heading = leftOf[heading];
        }
    }
    return heading;
}
