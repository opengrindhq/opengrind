function eatCandies(sizes) {
    const n = sizes.length;
    let leftTotal = sizes[0];
    let rightTotal = 0;
    let moves = 1;
    let lo = 1, hi = n - 1;
    let prev = leftTotal;
    let leftTurn = false;
    while (lo <= hi) {
        let s = 0;
        if (leftTurn) {
            while (lo <= hi && s <= prev) { s += sizes[lo]; lo++; }
            leftTotal += s;
        } else {
            while (lo <= hi && s <= prev) { s += sizes[hi]; hi--; }
            rightTotal += s;
        }
        moves++;
        prev = s;
        leftTurn = !leftTurn;
    }
    return [moves, leftTotal, rightTotal];
}
