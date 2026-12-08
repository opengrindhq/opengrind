class Solution {
    public String validateEmail(String email) {
        int at = email.indexOf('@');
        if (at < 0 || email.indexOf('@', at + 1) >= 0) return "Rejected";
        if (at == 0 || at == email.length() - 1) return "Rejected";
        int dot = email.lastIndexOf('.');
        if (dot < at) return "Rejected";
        if (email.length() - dot - 1 < 2) return "Rejected";
        return "Accepted";
    }
}
