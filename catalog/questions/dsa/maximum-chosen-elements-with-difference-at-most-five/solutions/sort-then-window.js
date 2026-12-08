function maxChosen(heights) {
    const values = [...heights].sort((a, b) => a - b);
    let best = 0, left = 0;
    for (let right = 0; right < values.length; right++) {
        while (values[right] - values[left] > 5) left++;
        best = Math.max(best, right - left + 1);
    }
    return best;
}
