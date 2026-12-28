function smallestNumber(num, t) {
    let rest = t;
    const need = { 2: 0, 3: 0, 5: 0, 7: 0 };
    for (const p of [2, 3, 5, 7]) {
        while (rest % p === 0) {
            rest /= p;
            need[p]++;
        }
    }
    if (rest !== 1) return "-1";
    const twos = need[2], threes = need[3], fives = need[5], sevens = need[7];

    // Powers of 2 and 3 that each digit supplies. Digits 5 and 7 supply only themselves.
    const exp2 = [0, 0, 1, 0, 2, 0, 1, 0, 3, 0];
    const exp3 = [0, 0, 0, 1, 0, 0, 1, 0, 0, 2];
    const digits23 = [2, 3, 4, 6, 8, 9];
    // best[x][y]: the shortest sorted digit string from 2, 3, 4, 6, 8, 9 that supplies x twos and y threes.
    const best = [];
    for (let x = 0; x <= twos; x++) {
        best.push([]);
        for (let y = 0; y <= threes; y++) {
            if (x === 0 && y === 0) {
                best[x].push("");
                continue;
            }
            // Try each digit in turn on the best string for what that digit leaves.
            const options = [];
            for (const d of digits23) {
                const px = Math.max(0, x - exp2[d]), py = Math.max(0, y - exp3[d]);
                if (px === x && py === y) continue;
                options.push((best[px][py] + String(d)).split("").sort().join(""));
            }
            let choice = options[0];
            for (const s of options) {
                if (s.length < choice.length || (s.length === choice.length && s < choice)) choice = s;
            }
            best[x].push(choice);
        }
    }

    const length = num.length;
    const got2 = [0], got3 = [0], got5 = [0], got7 = [0], zeroFree = [true];
    for (let i = 0; i < length; i++) {
        const g = num.charCodeAt(i) - 48;
        got2.push(got2[i] + exp2[g]);
        got3.push(got3[i] + exp3[g]);
        got5.push(got5[i] + (g === 5 ? 1 : 0));
        got7.push(got7[i] + (g === 7 ? 1 : 0));
        zeroFree.push(zeroFree[i] && g !== 0);
    }

    const fill = (m, base, f5, f7) => {
        const digits = (base + "5".repeat(f5) + "7".repeat(f7)).split("").sort().join("");
        return "1".repeat(m - digits.length) + digits;
    };

    if (zeroFree[length] && got2[length] >= twos && got3[length] >= threes && got5[length] >= fives && got7[length] >= sevens) {
        return num;
    }
    for (let i = length - 1; i >= 0; i--) {
        if (!zeroFree[i]) continue;
        const room = length - i - 1;
        for (let d = num.charCodeAt(i) - 48 + 1; d <= 9; d++) {
            const left2 = Math.max(0, twos - got2[i] - exp2[d]);
            const left3 = Math.max(0, threes - got3[i] - exp3[d]);
            const left5 = Math.max(0, fives - got5[i] - (d === 5 ? 1 : 0));
            const left7 = Math.max(0, sevens - got7[i] - (d === 7 ? 1 : 0));
            const base = best[left2][left3];
            const needed = base.length + left5 + left7;
            if (needed <= room) return num.slice(0, i) + String(d) + fill(room, base, left5, left7);
        }
    }
    const base = best[twos][threes];
    const size = Math.max(length + 1, base.length + fives + sevens);
    return fill(size, base, fives, sevens);
}
