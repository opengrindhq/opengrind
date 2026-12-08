class Solution {
    public String validIPAddress(String queryIP) {
        // A negative limit keeps empty parts, so a trailing separator still counts as a part.
        String[] ipv4Parts = queryIP.split("\\.", -1);
        if (ipv4Parts.length == 4) {
            boolean ok = true;
            for (String part : ipv4Parts) {
                if (part.isEmpty() || part.length() > 3) { ok = false; break; }
                for (char c : part.toCharArray()) {
                    if (c < '0' || c > '9') ok = false;
                }
                if (!ok) break;
                // A part with a leading zero is only allowed when it is exactly "0".
                if (part.length() > 1 && part.charAt(0) == '0') { ok = false; break; }
                if (Integer.parseInt(part) > 255) { ok = false; break; }
            }
            if (ok) return "IPv4";
        }

        String[] ipv6Groups = queryIP.split(":", -1);
        if (ipv6Groups.length == 8) {
            boolean ok = true;
            for (String group : ipv6Groups) {
                if (group.isEmpty() || group.length() > 4) { ok = false; break; }
                for (char c : group.toCharArray()) {
                    if (Character.digit(c, 16) < 0) ok = false;
                }
                if (!ok) break;
            }
            if (ok) return "IPv6";
        }
        return "Neither";
    }
}
