function flips(button, bulb) {
    if (button === 1) return true;
    if (button === 2) return bulb % 2 === 0;
    if (button === 3) return bulb % 2 === 1;
    return bulb % 3 === 1;
}

function press(pattern, row) {
    let result = "";
    for (let bulb = 0; bulb < pattern.length; bulb++) {
        if (row[bulb]) result += pattern[bulb] === "1" ? "0" : "1";
        else result += pattern[bulb];
    }
    return result;
}

/**
 * @param {number} n
 * @param {number} presses
 * @return {number}
 */
function flipLights(n, presses) {
    const wiring = []; // one row for each button: does it flip each bulb?
    for (let button = 1; button <= 4; button++) {
        const row = [];
        for (let bulb = 1; bulb <= n; bulb++) row.push(flips(button, bulb));
        wiring.push(row);
    }

    let reached = new Set(["1".repeat(n)]); // 1 is on, 0 is off
    for (let count = 1; count <= presses; count++) {
        const before = reached;
        reached = new Set();
        for (const pattern of before) {
            // A set keeps each pattern once, however many ways lead to it.
            for (const row of wiring) reached.add(press(pattern, row));
        }
    }
    return reached.size;
}
