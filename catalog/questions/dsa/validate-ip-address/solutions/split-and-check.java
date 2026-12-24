class Solution {
    public String validIPAddress(String queryIP) {
        // A negative limit keeps empty parts, so a trailing separator still counts as a part.
        String[] parts = queryIP.split("\\.", -1);
        if (parts.length == 4) {
            boolean valid = true;
            for (String part : parts) {
                boolean isNumber = part.length() >= 1 && part.length() <= 3
                        && part.chars().allMatch(c -> c >= '0' && c <= '9');
                boolean noExtraZero = part.equals("0") || !part.startsWith("0");
                boolean inRange = isNumber && Integer.parseInt(part) <= 255;
                if (!(isNumber && noExtraZero && inRange)) {
                    valid = false;
                    break;
                }
            }
            if (valid) return "IPv4";
        }

        String hexDigits = "0123456789abcdefABCDEF";
        String[] groups = queryIP.split(":", -1);
        if (groups.length == 8) {
            boolean valid = true;
            for (String group : groups) {
                boolean lengthOk = group.length() >= 1 && group.length() <= 4;
                boolean allHex = group.chars().allMatch(c -> hexDigits.indexOf(c) >= 0);
                if (!(lengthOk && allHex)) {
                    valid = false;
                    break;
                }
            }
            if (valid) return "IPv6";
        }
        return "Neither";
    }
}
