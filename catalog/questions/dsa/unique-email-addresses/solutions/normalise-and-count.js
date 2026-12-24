/**
 * @param {string[]} emails
 * @return {number}
 */
function numUniqueEmails(emails) {
    const seen = new Set();
    for (const email of emails) {
        const at = email.indexOf("@");
        let name = "";
        for (let i = 0; i < at; i++) {
            const c = email[i];
            if (c === "+") break;  // the first plus ends the name
            if (c !== ".") name += c;
        }
        const mailbox = name + email.slice(at);  // the domain keeps its dots
        seen.add(mailbox);  // a mailbox already in the set changes nothing
    }
    return seen.size;
}
