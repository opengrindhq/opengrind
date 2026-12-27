class Solution {
    public String validateEmail(String email) {
        int ats = 0;
        for (int i = 0; i < email.length(); i++) {
            if (email.charAt(i) == '@') ats++;
        }
        if (ats != 1) return "Rejected";
        int at = email.indexOf('@');
        if (at == 0 || at == email.length() - 1) return "Rejected";
        int dot = email.lastIndexOf('.');  // the final dot, or -1 when there is none
        if (dot < at) return "Rejected";  // every other dot is even earlier
        int after = email.length() - dot - 1;
        if (after < 2) return "Rejected";
        return "Accepted";
    }
}
