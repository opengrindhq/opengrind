class Solution {
    private static final String SPECIAL = "!@#$%^&*()-+";

    public boolean strongPasswordCheckerIi(String password) {
        if (password.length() < 8) {
            return false;
        }
        boolean hasLower = false, hasUpper = false, hasDigit = false, hasSpecial = false;
        for (char c : password.toCharArray()) {
            if (Character.isLowerCase(c)) {
                hasLower = true;
            } else if (Character.isUpperCase(c)) {
                hasUpper = true;
            } else if (Character.isDigit(c)) {
                hasDigit = true;
            } else if (SPECIAL.indexOf(c) >= 0) {
                hasSpecial = true;
            }
        }
        if (!(hasLower && hasUpper && hasDigit && hasSpecial)) {
            return false;
        }
        for (int i = 1; i < password.length(); i++) {
            if (password.charAt(i) == password.charAt(i - 1)) {
                return false;
            }
        }
        return true;
    }
}
