function checkPasswords(passwords, commonWords) {
    const lower = "abcdefghijklmnopqrstuvwxyz";
    const upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    const digits = "0123456789";
    const onlyFrom = (s, chars) => [...s].every(c => chars.includes(c));
    return passwords.map(pw => {
        const weak = pw.length < 6
            || onlyFrom(pw, digits)
            || onlyFrom(pw, lower)
            || onlyFrom(pw, upper)
            || commonWords.some(w => pw.includes(w));
        return weak ? "weak" : "strong";
    });
}
