function countDeployments(entries) {
    const record = /^[ \t\r\n]*\{[ \t\r\n]*"status"[ \t\r\n]*:[ \t\r\n]*"(success|failed)"[ \t\r\n]*\}[ \t\r\n]*$/;
    const counts = [0, 0, 0];
    for (const entry of entries) {
        const match = record.exec(entry);
        if (match === null) {
            counts[2]++;
        } else if (match[1] === 'success') {
            counts[0]++;
        } else {
            counts[1]++;
        }
    }
    return counts;
}
