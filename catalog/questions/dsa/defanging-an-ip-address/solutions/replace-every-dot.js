/**
 * @param {string} address
 * @return {string}
 */
function defangIPaddr(address) {
    const out = [];
    for (let i = 0; i < address.length; i++) {
        const ch = address[i];
        if (ch === ".") {
            out.push("[.]");
        } else {
            out.push(ch);
        }
    }
    return out.join("");
}
