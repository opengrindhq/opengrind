class Solution {
    public String maskPersonalInfo(String s) {
        if (s.contains("@")) {
            String lower = s.toLowerCase();  // lowercase first, so the domain changes too
            int at = lower.indexOf('@');
            String name = lower.substring(0, at);
            String domain = lower.substring(at + 1);
            return name.charAt(0) + "*****" + name.charAt(name.length() - 1) + "@" + domain;
        }
        StringBuilder builder = new StringBuilder();
        for (char c : s.toCharArray()) {
            if (Character.isDigit(c)) builder.append(c);
        }
        String digits = builder.toString();
        int codeLength = digits.length() - 10;  // the digits in front of the local number
        String prefix = "";
        if (codeLength > 0) prefix = "+" + "*".repeat(codeLength) + "-";
        return prefix + "***-***-" + digits.substring(digits.length() - 4);
    }
}
