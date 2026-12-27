function validateEmail(email) {
    let ats = 0;
    for (const ch of email) {
        if (ch === '@') ats++;
    }
    if (ats !== 1) return "Rejected";
    const at = email.indexOf('@');
    if (at === 0 || at === email.length - 1) return "Rejected";
    const dot = email.lastIndexOf('.');  // the final dot, or -1 when there is none
    if (dot < at) return "Rejected";  // every other dot is even earlier
    const after = email.length - dot - 1;
    if (after < 2) return "Rejected";
    return "Accepted";
}
