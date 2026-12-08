function auditIds(ids) {
    let verified = 1, total = 0;
    let previous = null;
    for (const value of ids) {
        total += value;
        const digits = new Set(String(value));
        if (previous !== null) {
            let shared = false;
            for (const c of digits) {
                if (previous.has(c)) shared = true;
            }
            if (!shared) verified = 0;
        }
        previous = digits;
    }
    return [verified, total];
}
