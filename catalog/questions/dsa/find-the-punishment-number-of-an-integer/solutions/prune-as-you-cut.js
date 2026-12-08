function punishmentNumber(n) {
    let total = 0;
    for (let i = 1; i <= n; i++) {
        if (canSplit(String(i * i), i, 0, 0)) total += i * i;
    }
    return total;
}

function canSplit(digits, target, start, running) {
    if (start === digits.length) return running === target;
    let piece = 0;
    for (let end = start; end < digits.length; end++) {
        piece = piece * 10 + Number(digits[end]);
        // Digits only make a piece bigger, so once the total passes the target, a longer piece can't fix it.
        if (running + piece > target) break;
        if (canSplit(digits, target, end + 1, running + piece)) return true;
    }
    return false;
}
