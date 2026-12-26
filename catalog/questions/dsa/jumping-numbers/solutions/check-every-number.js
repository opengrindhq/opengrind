function jumpingNumbers(n) {
    const result = [];
    for (let x = 0; x <= n; x++) {
        const s = String(x);
        let jumping = true;
        for (let i = 0; i + 1 < s.length; i++) {
            if (Math.abs(Number(s[i]) - Number(s[i + 1])) !== 1) {
                jumping = false;
                break;
            }
        }
        if (jumping) result.push(x);
    }
    return result;
}
