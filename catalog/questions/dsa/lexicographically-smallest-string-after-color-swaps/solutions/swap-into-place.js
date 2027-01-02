function smallestAfterColorSwaps(s, colors) {
    const letters = [...s];
    const colour = letters.map(c => colors[c.charCodeAt(0) - 97]);
    const n = letters.length;
    for (let place = 0; place < n; place++) {
        // The first letter after this place with a different colour.
        let other = place + 1;
        while (other < n && colour[other] === colour[place]) other++;
        let pick = place;
        if (other < n && letters[other] < letters[place]) pick = other;
        // Every letter it passes has the other colour, so each swap is allowed.
        for (let at = pick; at > place; at--) {
            [letters[at - 1], letters[at]] = [letters[at], letters[at - 1]];
            [colour[at - 1], colour[at]] = [colour[at], colour[at - 1]];
        }
    }
    return letters.join('');
}
