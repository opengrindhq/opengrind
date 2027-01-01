function averageMarks(initials, marks) {
    const out = [];
    for (let i = 0; i < initials.length; i++) {
        const total = marks[i][0] + marks[i][1] + marks[i][2];
        const whole = Math.floor(total / 3);  // Drops the fraction.
        out.push(initials[i] + " " + whole);
    }
    return out;
}
