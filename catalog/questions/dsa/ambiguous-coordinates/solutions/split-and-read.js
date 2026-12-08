function ambiguousCoordinates(s) {
    const digits = s.slice(1, -1);
    const answers = [];
    for (let cut = 1; cut < digits.length; cut++) {
        for (const x of readings(digits.slice(0, cut))) {
            for (const y of readings(digits.slice(cut))) {
                answers.push(`(${x}, ${y})`);
            }
        }
    }
    return answers;
}

function readings(part) {
    const found = [];
    if (part === "0" || part[0] !== "0") {
        found.push(part);
    }
    for (let cut = 1; cut < part.length; cut++) {
        const whole = part.slice(0, cut);
        const frac = part.slice(cut);
        if ((whole === "0" || whole[0] !== "0") && frac[frac.length - 1] !== "0") {
            found.push(`${whole}.${frac}`);
        }
    }
    return found;
}
