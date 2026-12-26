function findCity(ranges, ip) {
    // Multiply instead of shifting: shifts work on signed 32-bit values.
    const toNumber = (address) => {
        const parts = address.split(".");
        let value = 0;
        for (const part of parts) {
            value = value * 256 + Number(part);
        }
        return value;
    };
    const target = toNumber(ip);
    for (const [start, end, city] of ranges) {
        const startNumber = toNumber(start), endNumber = toNumber(end);
        if (startNumber <= target && target <= endNumber) {
            return city;
        }
    }
    return "";
}
