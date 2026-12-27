function firstDigits(digits, count) {
    return parseInt(digits.slice(0, count), 10);
}

function findIssuer(digits) {
    const one = firstDigits(digits, 1);
    if (one === 4) return "Lynx";
    if (digits.length >= 2) {
        const two = firstDigits(digits, 2);
        if (two === 34 || two === 37) return "Orca";
        if (two >= 51 && two <= 55) return "Heron";
    }
    if (digits.length >= 3) {
        const three = firstDigits(digits, 3);
        if (three >= 300 && three <= 305) return "Quill";
    }
    if (digits.length >= 4) {
        const four = firstDigits(digits, 4);
        if (four >= 6000 && four <= 6099) return "Fenwick";
    }
    return "Unknown";
}
