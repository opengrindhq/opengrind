function orderlyQueue(s, k) {
    if (k >= 2) {
        // Every order of the letters can be reached, so take the smallest order.
        return s.split("").sort().join("");
    }
    let best = s;
    for (let i = 0; i < s.length; i++) {
        // i moves send the first i letters to the back.
        const front = s.slice(0, i), rest = s.slice(i);
        const rotated = rest + front;
        if (rotated < best) best = rotated;
    }
    return best;
}
