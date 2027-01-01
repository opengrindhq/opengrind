function eatCandies(sizes) {
    let leftTotal = sizes[0], rightTotal = 0;
    let moves = 1;
    let last = sizes[0];  // what the previous move took
    let lo = 1, hi = sizes.length - 1;  // the candies still in the row
    let leftTurn = false;
    while (lo <= hi) {
        let taken = 0;
        while (lo <= hi && taken <= last) {
            let candy;
            if (leftTurn) {
                candy = sizes[lo];
                lo++;
            } else {
                candy = sizes[hi];
                hi--;
            }
            taken += candy;
        }
        if (leftTurn) {
            leftTotal += taken;
        } else {
            rightTotal += taken;
        }
        moves++;
        last = taken;
        leftTurn = !leftTurn;
    }
    return [moves, leftTotal, rightTotal];
}
