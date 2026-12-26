function countConfusingNumbers(n) {
    const digits = String(n);
    const length = digits.length;
    const power = [1];
    for (let i = 1; i < 12; i++) power.push(power[i - 1] * 5);

    // Every number from 1 to n whose digits are all turnable.
    // Shorter numbers: the first digit is 1, 6, 8 or 9, and each later digit is any of the five.
    let shorter = 0;
    for (let size = 1; size < length; size++) shorter += 4 * power[size - 1];
    let turnable = shorter;
    const valid = [0, 1, 6, 8, 9];
    let allTurnable = true;
    for (let i = 0; i < length; i++) {
        const d = Number(digits[i]);
        let smaller = 0;
        for (const x of valid) {
            if (x < d && !(i === 0 && x === 0)) smaller++;
        }
        const free = power[length - i - 1];
        const block = smaller * free;
        turnable += block;
        if (!isTurnable(d)) {
            allTurnable = false;
            break;
        }
    }
    if (allTurnable) turnable++;

    // Turnable numbers that turn into themselves are not confusing.
    let same = 0;
    for (let size = 1; size <= length; size++) {
        for (const text of mirrored(size)) {
            const inRange = text[0] !== "0" && Number(text) <= n;
            if (inRange) same++;
        }
    }
    return turnable - same;
}

function isTurnable(d) {
    return d === 0 || d === 1 || d === 6 || d === 8 || d === 9;
}

function turn(c) {
    if (c === "6") return "9";
    if (c === "9") return "6";
    return c;
}

// Every text of this many digits that turns into itself. The first digit fixes the last one.
function mirrored(size) {
    if (size === 0) return [""];
    if (size === 1) return ["0", "1", "8"];
    const inner = mirrored(size - 2);
    const out = [];
    for (const a of ["0", "1", "6", "8", "9"]) {
        for (const middle of inner) {
            out.push(a + middle + turn(a));
        }
    }
    return out;
}
