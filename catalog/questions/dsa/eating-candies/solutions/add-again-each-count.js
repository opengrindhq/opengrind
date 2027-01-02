function eatCandies(sizes) {
    let leftTotal = sizes[0], rightTotal = 0;
    let moves = 1;
    let last = sizes[0];  // what the previous move took
    let lo = 1, hi = sizes.length - 1;  // the candies still in the row
    let leftTurn = false;
    while (lo <= hi) {
        let count = 0;
        let taken = 0;
        while (taken <= last && count < hi - lo + 1) {
            count++;
            taken = 0;  // add this many candies from zero
            for (let k = 0; k < count; k++) {
                const i = leftTurn ? lo + k : hi - k;
                taken += sizes[i];
            }
        }
        if (leftTurn) {
            leftTotal += taken;
            lo += count;
        } else {
            rightTotal += taken;
            hi -= count;
        }
        moves++;
        last = taken;
        leftTurn = !leftTurn;
    }
    return [moves, leftTotal, rightTotal];
}
