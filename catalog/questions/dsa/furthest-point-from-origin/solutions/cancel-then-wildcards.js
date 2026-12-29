function furthestDistanceFromOrigin(moves) {
    let left = 0, right = 0, wildcards = 0;
    for (const move of moves) {
        if (move === 'L') left++;
        else if (move === 'R') right++;
        else wildcards++;
    }
    const gap = Math.abs(left - right);  // how far from 0 the fixed steps alone finish
    const furthest = gap + wildcards;
    return furthest;
}
