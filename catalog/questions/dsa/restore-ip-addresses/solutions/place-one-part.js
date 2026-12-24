function restoreIpAddresses(s) {
    const answers = [];
    const parts = []; // the parts taken so far, shared by every call

    const place = (start) => {
        if (parts.length === 4) {
            if (start === s.length) {
                const address = parts.join(".");
                answers.push(address);
            }
            return;
        }
        for (let length = 1; length <= 3; length++) {
            const end = start + length;
            if (end > s.length) break;
            const part = s.slice(start, end);
            const value = Number(part);
            const leadingZero = length > 1 && part[0] === "0";
            const allowed = value <= 255 && !leadingZero;
            if (!allowed) continue;
            parts.push(part);
            place(end);
            parts.pop();
        }
    };

    place(0);
    return answers;
}
