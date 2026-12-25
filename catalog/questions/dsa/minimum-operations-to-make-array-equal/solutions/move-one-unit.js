function minOperations(n) {
    const boxes = Array.from({length: n}, (_, i) => 2 * i + 1);
    let moves = 0;
    while (true) {
        let top = 0, bottom = 0;
        for (let i = 1; i < n; i++) {
            if (boxes[i] > boxes[top]) top = i;
            if (boxes[i] < boxes[bottom]) bottom = i;
        }
        if (boxes[top] == boxes[bottom]) return moves;
        boxes[top] -= 1;
        boxes[bottom] += 1;
        moves += 1;
    }
}
