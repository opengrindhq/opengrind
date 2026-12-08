/**
 * @param {string} queryIP
 * @return {string}
 */
function validIPAddress(queryIP) {
    // Splitting keeps empty parts, so a trailing separator still counts as a part.
    const ipv4Parts = queryIP.split(".");
    if (ipv4Parts.length === 4 && ipv4Parts.every((part) => /^(0|[1-9][0-9]{0,2})$/.test(part) && Number(part) <= 255)) {
        return "IPv4";
    }
    const ipv6Groups = queryIP.split(":");
    if (ipv6Groups.length === 8 && ipv6Groups.every((group) => /^[0-9a-fA-F]{1,4}$/.test(group))) {
        return "IPv6";
    }
    return "Neither";
}
