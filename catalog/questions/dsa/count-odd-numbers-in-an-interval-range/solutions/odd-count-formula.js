function countOdds(low, high) {
    // From 0 to high there are high + 1 numbers. Pair each even one with the odd one after it: one odd to a pair.
    const up_to_high = Math.floor((high + 1) / 2);
    // From 0 to low - 1 there are low numbers. One left over is always even, so rounding down is safe.
    const below_low = Math.floor(low / 2);
    const answer = up_to_high - below_low;
    return answer;
}
