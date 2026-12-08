class Solution {
    public String findIssuer(String digits) {
        if (digits.charAt(0) == '4') {
            return "Lynx";
        }
        if (digits.length() >= 2) {
            int two = Integer.parseInt(digits.substring(0, 2));
            if (two == 34 || two == 37) {
                return "Orca";
            }
            if (two >= 51 && two <= 55) {
                return "Heron";
            }
        }
        if (digits.length() >= 3) {
            int three = Integer.parseInt(digits.substring(0, 3));
            if (three >= 300 && three <= 305) {
                return "Quill";
            }
        }
        if (digits.length() >= 4) {
            int four = Integer.parseInt(digits.substring(0, 4));
            if (four >= 6000 && four <= 6099) {
                return "Fenwick";
            }
        }
        return "Unknown";
    }
}
