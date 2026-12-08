/**
 * @param {number[]} digits
 * @return {string}
 */
function largestMultipleOfThree(digits) {
    const count = new Array(10).fill(0);
    let total = 0;
    for (const d of digits) {
        count[d]++;
        total += d;
    }
    const need = total % 3;
    // Dropping one digit keeps more digits, so try that first.
    if (need !== 0 && !dropSmallest(count, need, 1) && !dropSmallest(count, 3 - need, 2)) {
        return "";
    }
    let kept = "";
    for (let d = 9; d >= 0; d--) {
        kept += String(d).repeat(count[d]);
    }
    if (kept === "") return "";
    return kept[0] === "0" ? "0" : kept;
}

// Remove the howMany smallest digits whose remainder is residue. False if there are too few.
function dropSmallest(count, residue, howMany) {
    let available = 0;
    for (let d = residue; d <= 9; d += 3) available += count[d];
    if (available < howMany) return false;
    for (let d = residue; d <= 9 && howMany > 0; d += 3) {
        const take = Math.min(count[d], howMany);
        count[d] -= take;
        howMany -= take;
    }
    return true;
}
