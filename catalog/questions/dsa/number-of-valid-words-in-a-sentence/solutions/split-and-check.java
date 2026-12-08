class Solution {
    public int countValidWords(String sentence) {
        int count = 0;
        for (String token : sentence.trim().split(" +")) {
            if (!token.isEmpty() && isValid(token)) {
                count++;
            }
        }
        return count;
    }

    private static boolean isValid(String token) {
        int hyphens = 0, marks = 0;
        int n = token.length();
        for (int i = 0; i < n; i++) {
            char ch = token.charAt(i);
            if (Character.isDigit(ch)) return false;
            if (ch == '-') {
                hyphens++;
                if (hyphens > 1 || i == 0 || i == n - 1) return false;
                if (!Character.isLowerCase(token.charAt(i - 1)) || !Character.isLowerCase(token.charAt(i + 1))) return false;
            } else if (ch == '!' || ch == '.' || ch == ',') {
                marks++;
                if (marks > 1 || i != n - 1) return false;
            }
        }
        return true;
    }
}
