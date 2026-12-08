function findIssuer(digits) {
    if (digits[0] === '4') return "Lynx";
    if (digits.length >= 2) {
        const two = parseInt(digits.slice(0, 2), 10);
        if (two === 34 || two === 37) return "Orca";
        if (two >= 51 && two <= 55) return "Heron";
    }
    if (digits.length >= 3) {
        const three = parseInt(digits.slice(0, 3), 10);
        if (three >= 300 && three <= 305) return "Quill";
    }
    if (digits.length >= 4) {
        const four = parseInt(digits.slice(0, 4), 10);
        if (four >= 6000 && four <= 6099) return "Fenwick";
    }
    return "Unknown";
}
