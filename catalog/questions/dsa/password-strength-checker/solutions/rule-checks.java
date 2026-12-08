class Solution {
    public String[] checkPasswords(String[] passwords, String[] commonWords) {
        String lower = "abcdefghijklmnopqrstuvwxyz";
        String upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        String digits = "0123456789";
        String[] result = new String[passwords.length];
        for (int i = 0; i < passwords.length; i++) {
            String pw = passwords[i];
            boolean weak = pw.length() < 6 || onlyFrom(pw, digits) || onlyFrom(pw, lower) || onlyFrom(pw, upper);
            for (String word : commonWords) {
                if (pw.contains(word)) weak = true;
            }
            result[i] = weak ? "weak" : "strong";
        }
        return result;
    }

    private static boolean onlyFrom(String s, String chars) {
        for (char c : s.toCharArray()) {
            if (chars.indexOf(c) < 0) return false;
        }
        return true;
    }
}
