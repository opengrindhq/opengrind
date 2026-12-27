class Solution {
    private static final String LOWER = "abcdefghijklmnopqrstuvwxyz";
    private static final String UPPER = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private static final String DIGITS = "0123456789";

    private static boolean onlyFrom(String text, String kind) {
        for (int at = 0; at < text.length(); at++) {
            if (kind.indexOf(text.charAt(at)) < 0) return false; // one character of another kind is enough
        }
        return true;
    }

    public String[] checkPasswords(String[] passwords, String[] commonWords) {
        String[] result = new String[passwords.length];
        for (int i = 0; i < passwords.length; i++) {
            String pw = passwords[i];
            boolean tooShort = pw.length() < 6;
            boolean allDigits = onlyFrom(pw, DIGITS);
            boolean allLower = onlyFrom(pw, LOWER);
            boolean allUpper = onlyFrom(pw, UPPER);
            boolean hasWord = false;
            for (String word : commonWords) {
                int start = pw.indexOf(word); // where the word begins, or -1
                if (start >= 0) {
                    hasWord = true;
                    break;
                }
            }
            boolean weak = tooShort || allDigits || allLower || allUpper || hasWord;
            result[i] = weak ? "weak" : "strong";
        }
        return result;
    }
}
