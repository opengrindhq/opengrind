function ipsWithServerErrors(lines) {
    const found = new Set();
    for (const line of lines) {
        const [before, request, after] = line.split('"'); // the only two quotes are around the request
        const ip = before.trim().split(' ')[0];
        const status = after.trim().split(' ')[0];
        const serverError = status[0] === '5';
        if (serverError) found.add(ip);
    }
    return [...found];
}
