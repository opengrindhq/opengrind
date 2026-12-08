function strongPasswordCheckerIi(password) {
    if (password.length < 8) return false;
    const special = "!@#$%^&*()-+";
    let hasLower = false, hasUpper = false, hasDigit = false, hasSpecial = false;
    for (const c of password) {
        if (c >= "a" && c <= "z") hasLower = true;
        else if (c >= "A" && c <= "Z") hasUpper = true;
        else if (c >= "0" && c <= "9") hasDigit = true;
        else if (special.includes(c)) hasSpecial = true;
    }
    if (!(hasLower && hasUpper && hasDigit && hasSpecial)) return false;
    for (let i = 1; i < password.length; i++) {
        if (password[i] === password[i - 1]) return false;
    }
    return true;
}
