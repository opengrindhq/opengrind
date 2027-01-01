function averageMarks(initials, marks) {
    const out = [];
    for (let i = 0; i < initials.length; i++) {
        const total = marks[i][0] + marks[i][1] + marks[i][2];
        let left = total;
        let whole = 0;
        while (left >= 3) {
            left -= 3;  // One point for each of the three shares.
            whole++;
        }
        out.push(initials[i] + " " + whole);
    }
    return out;
}
