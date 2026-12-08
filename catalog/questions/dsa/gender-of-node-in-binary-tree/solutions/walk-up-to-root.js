function nodeGender(n, k) {
    let flipped = false;
    for (let level = n; level > 1; level--) {
        if (k % 2 === 0) flipped = !flipped;
        k = Math.floor((k + 1) / 2);
    }
    return flipped ? 'F' : 'M';
}
