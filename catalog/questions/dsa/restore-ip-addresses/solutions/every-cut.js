function restoreIpAddresses(s) {
    const answers = [];

    const valid = (part) =>
        part.length >= 1 && part.length <= 3 && (part === "0" || (part[0] !== "0" && Number(part) <= 255));

    for (let first = 1; first < s.length; first++) {
        for (let second = first + 1; second < s.length; second++) {
            for (let third = second + 1; third < s.length; third++) {
                const parts = [s.slice(0, first), s.slice(first, second), s.slice(second, third), s.slice(third)];
                const broken = parts.filter((part) => !valid(part)); // the parts that break a rule
                if (broken.length === 0) answers.push(parts.join("."));
            }
        }
    }
    return answers;
}
