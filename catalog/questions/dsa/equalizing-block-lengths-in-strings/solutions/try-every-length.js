function minAdditions(s) {
    const lengths = [];
    let i = 0;
    while (i < s.length) {
        let j = i;
        while (j < s.length && s[j] === s[i]) j++;
        lengths.push(j - i);
        i = j;
    }
    let best = -1;
    for (let target = 1; target <= s.length; target++) {
        let total = 0;
        let fits = true;
        for (const length of lengths) {
            if (length > target) {
                // A block can't shrink, so this length is out of reach.
                fits = false;
                break;
            }
            total += target - length;
        }
        if (fits && (best === -1 || total < best)) best = total;
    }
    return best;
}
