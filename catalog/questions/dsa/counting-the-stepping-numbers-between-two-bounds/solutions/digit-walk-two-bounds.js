/**
 * @param {string} low
 * @param {string} high
 * @return {number}
 */
function countSteppingNumbers(low, high) {
    const MOD = 1000000007;
    // The range includes both ends, so low is added back when it is stepping itself.
    const upToHigh = countUpTo(high);
    const upToLow = countUpTo(low);
    const addBack = isStepping(low) ? 1 : 0;
    const answer = upToHigh - upToLow + addBack;
    return ((answer % MOD) + MOD) % MOD;
}

function isStepping(text) {
    for (let i = 0; i + 1 < text.length; i++) {
        if (Math.abs(text.charCodeAt(i) - text.charCodeAt(i + 1)) !== 1) {
            return false;
        }
    }
    return true;
}

// Stepping numbers from 1 up to bound, both included.
function countUpTo(bound) {
    const memo = new Array((bound.length + 1) * 44).fill(-1);
    return walk(bound, 0, -1, true, false, memo);
}

// last is the digit placed before pos (-1 if none yet). tight means the digits so far equal the bound.
function walk(bound, pos, last, tight, started, memo) {
    const MOD = 1000000007;
    const n = bound.length;
    if (pos === n) {
        return started ? 1 : 0;
    }
    const key = ((pos * 11 + (last + 1)) * 2 + (tight ? 1 : 0)) * 2 + (started ? 1 : 0);
    if (memo[key] >= 0) {
        return memo[key];
    }
    const top = tight ? bound.charCodeAt(pos) - 48 : 9;
    let total = 0;
    for (let d = 0; d <= top; d++) {
        const stillTight = tight && d === top;
        if (!started) {
            if (d === 0) {
                total += walk(bound, pos + 1, -1, stillTight, false, memo);
            } else {
                total += walk(bound, pos + 1, d, stillTight, true, memo);
            }
        } else if (Math.abs(d - last) === 1) {
            total += walk(bound, pos + 1, d, stillTight, true, memo);
        }
    }
    total %= MOD;
    memo[key] = total;
    return total;
}
