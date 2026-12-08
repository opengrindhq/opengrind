function furthestDistanceFromOrigin(moves) {
    let left = 0, right = 0, wildcards = 0;
    for (const c of moves) {
        if (c === 'L') left++;
        else if (c === 'R') right++;
        else wildcards++;
    }
    return Math.abs(left - right) + wildcards;
}
