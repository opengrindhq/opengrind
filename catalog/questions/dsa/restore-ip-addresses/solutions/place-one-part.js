function restoreIpAddresses(s) {
    const answers = [];
    const parts = [];

    const isValid = (part) => part === "0" || (part[0] !== "0" && Number(part) <= 255);

    const place = (start) => {
        if (parts.length === 4) {
            if (start === s.length) answers.push(parts.join("."));
            return;
        }
        for (let length = 1; length <= 3 && start + length <= s.length; length++) {
            const part = s.slice(start, start + length);
            if (!isValid(part)) continue;
            parts.push(part);
            place(start + length);
            parts.pop();
        }
    };

    place(0);
    return answers;
}
