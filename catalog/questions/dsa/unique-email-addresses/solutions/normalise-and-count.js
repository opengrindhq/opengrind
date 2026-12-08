/**
 * @param {string[]} emails
 * @return {number}
 */
function numUniqueEmails(emails) {
    const seen = new Set();
    for (const email of emails) {
        const at = email.indexOf("@");
        let kept = "";
        for (let i = 0; i < at; i++) {
            const c = email[i];
            if (c === "+") break;
            if (c !== ".") kept += c;
        }
        seen.add(kept + email.slice(at));
    }
    return seen.size;
}
